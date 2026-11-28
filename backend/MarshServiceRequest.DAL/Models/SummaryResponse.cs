namespace MarshServiceRequest.DAL.Models;

public class SummaryResponse
{
    public string UserName { get; set; } = string.Empty;
    public int TotalRequests { get; set; }
    public int OpenRequests { get; set; }
    public int ClosedRequests { get; set; }
    public List<string> CommonIssues { get; set; } = [];
    public List<SummaryRequestItem> Requests { get; set; } = [];
    public string OverallSummary { get; set; } = string.Empty;
    public List<string> RecommendedNextActions { get; set; } = [];
    public string? AiSummary { get; set; }
}

public class SummaryRequestItem
{
    public int RequestId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime RaisedOn { get; set; }
}
