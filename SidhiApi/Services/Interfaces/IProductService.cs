using SidhiApi.DTOs.Product;
using SidhiApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SidhiApi.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetProductsAsync(string query = "");
        Task<ProductDto> GetProductByCodeAsync(string code);
        Task<ProductDto> AddProductAsync(ProductDto product);
        Task<ProductDto> UpdateProductAsync(string code, ProductDto product);
        Task<bool> DeleteProductAsync(string code);
    }
}
