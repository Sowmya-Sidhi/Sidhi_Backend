using SidhiApi.DTOs.DashBoard;
namespace SidhiApi.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    }
}
