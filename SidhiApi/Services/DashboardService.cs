using SidhiApi.DTOs.DashBoard;
using SidhiApi.Services.Interfaces;

namespace SidhiApi.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IMongoDbService _mongoService;

        public DashboardService(IMongoDbService mongoService)
        {
            _mongoService = mongoService;
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            var products = await _mongoService.GetAllProductsAsync();
            var categories = await _mongoService.GetCategoriesAsync();

            return new DashboardSummaryDto
            {
                TotalProducts = products.Count,
                TotalActiveProducts = products.Count(p => p.IsActive),
                TotalCategories = categories.Count
            };
        }
    }
}
