using SidhiApi.DTOs.Category;
using SidhiApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SidhiApi.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetCategoriesAsync();
        Task<CategoryDto> GetCategoryAsync(string id);
        Task<CategoryDto> AddCategoryAsync(CreateCategoryDto request);
        Task<CategoryDto> UpdateCategoryAsync(string id,CategoryDto request);
        Task<bool> DeleteCategoryAsync(string id);
    }


}
