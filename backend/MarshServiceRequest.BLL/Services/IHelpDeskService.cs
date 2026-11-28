using MarshServiceRequest.DAL.Models;

namespace MarshServiceRequest.BLL.Services;

public interface IHelpDeskService
{
    User? Authenticate(User user);
    List<ServiceRequest> GetAllRequests();
    List<ServiceRequest> GetRequestsByUser(string userName);
    int CreateRequest(ServiceRequest request, string currentUserName);
    bool UpdateRequest(ServiceRequest request, string currentUserName, bool isAdmin);
    ServiceRequest? GetRequestById(int requestId);
    bool ReopenRequest(ServiceRequest request, string currentUserName, bool isAdmin);
    bool CloseRequest(int requestId);
    bool DeleteRequest(int requestId, string currentUserName, bool isAdmin);
    User? GetUser(string userName);
    Task<SummaryResponse> GetSummaryAsync(string userName);
}
