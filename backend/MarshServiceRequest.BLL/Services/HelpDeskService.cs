using MarshServiceRequest.DAL.Models;
using MarshServiceRequest.DAL.Repositories;

namespace MarshServiceRequest.BLL.Services;

public sealed class HelpDeskService : IHelpDeskService
{
    private readonly IRepository _repository;
    private readonly IAiSummaryService _aiSummaryService;

    public HelpDeskService(IRepository repository, IAiSummaryService aiSummaryService)
    {
        _repository = repository;
        _aiSummaryService = aiSummaryService;
    }

    public User? Authenticate(User user) => _repository.Authenticate(user) ? _repository.GetUser(user.UserName) : null;
    public List<ServiceRequest> GetAllRequests() => _repository.ViewRequests();
    public List<ServiceRequest> GetRequestsByUser(string userName) => _repository.GetRequestBySP(userName);

    public int CreateRequest(ServiceRequest request, string currentUserName)
    {
        request.RaisedBy = currentUserName;
        request.RaisedOn = DateTime.Now;
        request.ReqStatus = 1; // seeded StatusId for "New"
        return _repository.RaiseRequest(request);
    }

    public bool UpdateRequest(ServiceRequest request, string currentUserName, bool isAdmin)
    {
        var existing = _repository.GetRequestById(request.RequestId);
        if (existing is null || (!isAdmin && existing.RaisedBy != currentUserName)) return false;
        if (existing.Status?.Description == "Closed") return false;
        if (string.IsNullOrWhiteSpace(request.Description) || request.Description.Trim().Length > 50) return false;
        if (string.IsNullOrWhiteSpace(request.Details) || request.Details.Trim().Length > 100) return false;
        existing.Description = request.Description.Trim();
        existing.Details = request.Details.Trim();
        return _repository.UpdateRequest(existing);
    }

    public ServiceRequest? GetRequestById(int requestId) => _repository.GetRequestById(requestId);

    public bool ReopenRequest(ServiceRequest request, string currentUserName, bool isAdmin)
    {
        var existing = _repository.GetRequestById(request.RequestId);
        if (existing is null || (!isAdmin && existing.RaisedBy != currentUserName)) return false;
        if (existing.Status?.Description != "Closed") return false;
        if (string.IsNullOrWhiteSpace(request.Justification) || request.Justification.Trim().Length > 50) return false;
        existing.Justification = request.Justification.Trim();
        return _repository.ReOpenRequest(existing);
    }

    public bool CloseRequest(int requestId) => _repository.CloseRequest(requestId);

    public bool DeleteRequest(int requestId, string currentUserName, bool isAdmin)
    {
        var existing = _repository.GetRequestById(requestId);
        if (existing is null || (!isAdmin && existing.RaisedBy != currentUserName)) return false;
        return _repository.DeleteRequest(requestId);
    }

    public User? GetUser(string userName) => _repository.GetUser(userName);

    public async Task<SummaryResponse> GetSummaryAsync(string userName)
    {
        var summary = await _repository.GetSummaryRequestByUserAsync(userName);
        summary.AiSummary = await _aiSummaryService.GenerateSummaryAsync(summary);
        return summary;
    }
}
