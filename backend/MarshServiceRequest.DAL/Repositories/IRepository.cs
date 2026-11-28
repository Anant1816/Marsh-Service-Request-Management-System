using MarshServiceRequest.DAL.Models;

namespace MarshServiceRequest.DAL.Repositories;

// Signatures retained from the assessment specification.
public interface IRepository
{
    bool Authenticate(User user);
    List<ServiceRequest> ViewRequests();
    List<ServiceRequest> ViewRequests(string userName);
    int RaiseRequest(ServiceRequest newRequest);
    bool UpdateRequest(ServiceRequest request);
    ServiceRequest? GetRequestById(int requestId);
    bool ReOpenRequest(ServiceRequest request);
    List<ServiceRequest> GetRequestBySP(string userName);
    bool CloseRequest(int requestId);
    bool DeleteRequest(int requestId);
    User? GetUser(string userName);
    Task<SummaryResponse> GetSummaryRequestByUserAsync(string userName);
}
