using AutoMapper;
using SidhiApi.DTOs.Category;
using SidhiApi.Helper;
using SidhiApi.Models;
using SidhiApi.Services.Interfaces;
using System.Security.Claims;

namespace SidhiApi.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IMapper _mapper;
        private readonly IMongoDbService _mongoService;
        private readonly AuditService _auditService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CategoryService(
            IMapper mapper,
            IMongoDbService mongoService,
            AuditService auditService,
            IHttpContextAccessor httpContextAccessor)
        {
            _mapper = mapper;
            _mongoService = mongoService;
            _auditService = auditService;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetUserId() =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? "system";

        // GET ALL
        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            var categories = await _mongoService.GetCategoriesAsync();
            return _mapper.Map<List<CategoryDto>>(categories);
        }

        // GET BY ID
        public async Task<CategoryDto> GetCategoryAsync(string id)
        {
            var category = await _mongoService.GetCategoryByIdAsync(id);
            return _mapper.Map<CategoryDto>(category);
        }

        // ADD CATEGORY
        public async Task<CategoryDto> AddCategoryAsync(CreateCategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Category name cannot be empty.");

            var categories = await _mongoService.GetCategoriesAsync();

            if (categories.Any(c => c.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Category already exists.");

            var newCategory = _mapper.Map<Category>(dto);

            AuditHelper.SetAuditFields(newCategory, GetUserId(), true);

            await _mongoService.AddCategoryAsync(newCategory);
            _auditService.LogAction(GetUserId(), "Created Category", $"Name: {newCategory.Name}");

            return _mapper.Map<CategoryDto>(newCategory);
        }

        // UPDATE CATEGORY
        public async Task<CategoryDto> UpdateCategoryAsync(string id, CategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Category name cannot be empty.");

            var existing = await _mongoService.GetCategoryByIdAsync(id);
            if (existing == null)
                throw new Exception("Category not found.");

            var products = await _mongoService.GetProductsAsync();
            bool inUse = products.Any(p => p.CategoryName == existing.Name);

            if (inUse && !existing.Name.Equals(dto.Name, StringComparison.OrdinalIgnoreCase))
                throw new Exception("Cannot rename category because it's used by products.");

            existing.Name = dto.Name;

            AuditHelper.SetAuditFields(existing, GetUserId(), false);

            await _mongoService.UpdateCategoryAsync(existing);
            _auditService.LogAction(GetUserId(), "Updated Category", $"Name: {existing.Name}");

            return _mapper.Map<CategoryDto>(existing);
        }

        // DELETE CATEGORY
        public async Task<bool> DeleteCategoryAsync(string id)
        {
            var existing = await _mongoService.GetCategoryByIdAsync(id);
            if (existing == null)
                return false;

            var products = await _mongoService.GetProductsAsync();
            if (products.Any(p => p.CategoryName == existing.Name))
                throw new Exception("Cannot delete category. It is used by products.");

            await _mongoService.DeleteCategoryAsync(id);
            _auditService.LogAction(GetUserId(), "Deleted Category", $"Name: {existing.Name}");

            return true;
        }
    }
}
