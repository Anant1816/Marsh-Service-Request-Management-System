using MarshServiceRequest.DAL.Data;
using MarshServiceRequest.DAL.Models;
using MarshServiceRequest.DAL.Security;
using Microsoft.EntityFrameworkCore;

namespace MarshServiceRequest.DAL.Repositories;

public sealed class Repository : IRepository
{
    private readonly HelpDeskDbContext _db;
    private readonly IPasswordHasher _passwordHasher;

    public Repository(HelpDeskDbContext db, IPasswordHasher passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public bool Authenticate(User user)
    {
        var existing = GetUser(user.UserName);
        return existing is not null && _passwordHasher.VerifyPassword(user.Password, existing.PasswordHash);
    }

    public List<ServiceRequest> ViewRequests() => _db.ServiceRequests
        .Include(x => x.Status).OrderByDescending(x => x.RaisedOn).ToList();

    public List<ServiceRequest> ViewRequests(string userName) => _db.ServiceRequests
        .Include(x => x.Status).Where(x => x.RaisedBy == userName)
        .OrderByDescending(x => x.RaisedOn).ToList();

    public int RaiseRequest(ServiceRequest newRequest)
    {
        _db.ServiceRequests.Add(newRequest);
        _db.SaveChanges();
        return newRequest.RequestId;
    }

    public bool UpdateRequest(ServiceRequest request)
    {
        var existing = _db.ServiceRequests.FirstOrDefault(x => x.RequestId == request.RequestId);
        if (existing is null) return false;
        existing.Description = request.Description;
        existing.Details = request.Details;
        _db.SaveChanges();
        return true;
    }

    public ServiceRequest? GetRequestById(int requestId) => _db.ServiceRequests
        .Include(x => x.Status).FirstOrDefault(x => x.RequestId == requestId);

    public bool ReOpenRequest(ServiceRequest request)
    {
        var existing = _db.ServiceRequests.FirstOrDefault(x => x.RequestId == request.RequestId);
        var newStatus = _db.Statuses.FirstOrDefault(x => x.Description == "New");
        if (existing is null || newStatus is null) return false;
        existing.ReqStatus = newStatus.StatusId;
        existing.Justification = request.Justification;
        _db.SaveChanges();
        return true;
    }

    public List<ServiceRequest> GetRequestBySP(string userName) => ViewRequests(userName);

    public bool CloseRequest(int requestId)
    {
        var existing = _db.ServiceRequests.FirstOrDefault(x => x.RequestId == requestId);
        var closedStatus = _db.Statuses.FirstOrDefault(x => x.Description == "Closed");
        if (existing is null || closedStatus is null) return false;
        existing.ReqStatus = closedStatus.StatusId;
        _db.SaveChanges();
        return true;
    }

    public bool DeleteRequest(int requestId)
    {
        var existing = _db.ServiceRequests.FirstOrDefault(x => x.RequestId == requestId);
        if (existing is null) return false;
        _db.ServiceRequests.Remove(existing);
        _db.SaveChanges();
        return true;
    }

    public User? GetUser(string userName) => _db.Users
        .Include(x => x.Role).FirstOrDefault(x => x.UserName == userName);

    public async Task<SummaryResponse> GetSummaryRequestByUserAsync(string userName)
    {
        var requests = await _db.ServiceRequests.Include(x => x.Status)
            .Where(x => x.RaisedBy == userName).OrderByDescending(x => x.RaisedOn).ToListAsync();
        var items = requests.Select(x => new SummaryRequestItem
        {
            RequestId = x.RequestId,
            Description = x.Description,
            Details = x.Details,
            Status = x.Status?.Description ?? "Unknown",
            RaisedOn = x.RaisedOn
        }).ToList();
        var commonIssues = requests.GroupBy(x => x.Description.Trim(), StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(x => x.Count()).Take(5)
            .Select(x => $"{x.Key} ({x.Count()})").ToList();

        return new SummaryResponse
        {
            UserName = userName,
            TotalRequests = requests.Count,
            OpenRequests = requests.Count(x => x.Status?.Description == "New"),
            ClosedRequests = requests.Count(x => x.Status?.Description == "Closed"),
            CommonIssues = commonIssues,
            Requests = items,
            OverallSummary = requests.Count == 0
                ? "No service requests were found for this user."
                : $"{userName} has raised {requests.Count} service request(s), of which {requests.Count(x => x.Status?.Description == "New")} are open and {requests.Count(x => x.Status?.Description == "Closed")} are closed."
        };
    }
}
