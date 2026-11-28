using MarshServiceRequest.DAL.Models;

namespace MarshServiceRequest.BLL.Services;

public interface IAiSummaryService
{
    Task<string> GenerateSummaryAsync(SummaryResponse summary);
}
