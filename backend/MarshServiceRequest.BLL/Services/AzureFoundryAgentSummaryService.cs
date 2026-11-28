
using System.Text.Json;
using Azure.AI.Agents.Persistent;
using Azure.Identity;
using MarshServiceRequest.DAL.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace MarshServiceRequest.BLL.Services;

public sealed class AzureFoundryAgentSummaryService : IAiSummaryService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<AzureFoundryAgentSummaryService> _logger;
    private readonly SemaphoreSlim _agentLock = new(1, 1);

    private PersistentAgentsClient? _client;
    private PersistentAgent? _agent;

    public AzureFoundryAgentSummaryService(
        IConfiguration configuration,
        ILogger<AzureFoundryAgentSummaryService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string> GenerateSummaryAsync(SummaryResponse summary)
    {
        var endpoint = _configuration["AzureAI:ProjectEndpoint"];
        var model = _configuration["AzureAI:ModelDeploymentName"] ?? "gpt-4o";

        if (string.IsNullOrWhiteSpace(endpoint))
        {
            throw new InvalidOperationException(
                "Azure AI Foundry is not configured. Set AzureAI:ProjectEndpoint and sign in with 'az login'.");
        }

        try
        {
            var agent = await GetOrCreateAgentAsync(endpoint, model);

            // Create thread and extract its ID.
            var threadResponse = await _client!.Threads.CreateThreadAsync();
            var threadId = threadResponse.Value.Id;

            // Prepare employee request data.
            var payload = new
            {
                summary.UserName,
                summary.TotalRequests,
                summary.OpenRequests,
                summary.ClosedRequests,
                summary.CommonIssues,
                summary.Requests
            };

            var prompt =
                "Summarize this employee's IT service requests using ONLY the supplied data. " +
                "Return a clean Markdown table with exactly these rows/sections: Total Requests, Open Requests, Closed Requests, Common Issues, Overall Summary, Recommended Next Actions. " +
                "Do not invent events, causes, dates, or actions. If there are no requests, state that clearly. Data: " +
                JsonSerializer.Serialize(payload);

            // Send message to agent.
            await _client.Messages.CreateMessageAsync(
                threadId,
                MessageRole.User,
                prompt);

            // Create run and extract ThreadRun.
            var runResponse = await _client.Runs.CreateRunAsync(
                threadId,
                agent.Id);

            var run = runResponse.Value;
            var started = DateTime.UtcNow;

            // Poll until agent finishes.
            while (run.Status == RunStatus.Queued ||
                   run.Status == RunStatus.InProgress)
            {
                if (DateTime.UtcNow - started > TimeSpan.FromSeconds(90))
                {
                    throw new TimeoutException(
                        "Azure AI Agent did not finish within 90 seconds.");
                }

                await Task.Delay(700);

                var updatedRunResponse = await _client.Runs.GetRunAsync(
                    threadId,
                    run.Id);

                run = updatedRunResponse.Value;
            }

            // Validate run status.
            if (run.Status != RunStatus.Completed)
            {
                throw new InvalidOperationException(
                    run.LastError?.Message ??
                    $"Agent run ended with status {run.Status}.");
            }

            // Read agent response.
            string? responseText = null;

            await foreach (var message in _client.Messages.GetMessagesAsync(
                threadId: threadId,
                order: ListSortOrder.Ascending))
            {
                if (message.Role != MessageRole.Agent)
                    continue;

                foreach (var item in message.ContentItems)
                {
                    if (item is MessageTextContent textContent)
                    {
                        responseText = textContent.Text;
                    }
                }
            }

            return string.IsNullOrWhiteSpace(responseText)
                ? "Unable to generate summary. The AI Agent returned an empty response."
                : responseText;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Azure AI Foundry Agent summary failed for user {UserName}",
                summary.UserName);

            throw;
        }
    }

    private async Task<PersistentAgent> GetOrCreateAgentAsync(
        string endpoint,
        string model)
    {
        if (_agent is not null)
            return _agent;

        await _agentLock.WaitAsync();

        try
        {
            if (_agent is not null)
                return _agent;

            _client = new PersistentAgentsClient(
                endpoint,
                new DefaultAzureCredential());

            var agentName =
                _configuration["AzureAI:AgentName"] ??
                "ITSRP-Request-Summary-Agent";

            _agent = await _client.Administration.CreateAgentAsync(
                model: model,
                name: agentName,
                instructions:
                    "You are the IT Service Request Summary Agent for an organization. " +
                    "Analyze only the supplied request records. " +
                    "Always report total requests, open requests, closed requests, common issues, an overall summary, and recommended next actions. " +
                    "Be concise, factual, and return a readable Markdown table. Never fabricate data.");

            return _agent;
        }
        finally
        {
            _agentLock.Release();
        }
    }
}
