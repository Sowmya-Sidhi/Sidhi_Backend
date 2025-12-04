using AutoMapper;
using SidhiApi.Models;
using SidhiApi.Services.Interfaces;
using System.Security.Claims;
using SidhiApi.Helper;
using SidhiApi.Mappings;
using Microsoft.AspNetCore.Http;
using SidhiApi.DTOs.Product;
namespace SidhiApi.Services
{
    public class ProductService : IProductService
    {
            // Dependencies
            private readonly IMongoDbService _mongoService;
            private readonly AuditService _auditService;
            private readonly IMapper _mapper;
            //Httpcontextaccessor is used to access the current HTTP context, which includes information about the current request and user.
            private readonly IHttpContextAccessor _httpContextAccessor;

            // Constructor
            public ProductService(IMongoDbService mongoService, AuditService auditService, IHttpContextAccessor httpContextAccessor,IMapper mapper)
            {
                _mapper = mapper;
                _mongoService = mongoService;
                _auditService = auditService;
                _httpContextAccessor = httpContextAccessor;
            }

            // Private helper to get the current user's ID
            private string GetUserId() =>
                _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            // Public methods
            // GET ALL PRODUCTS
            public async Task<List<ProductDto>> GetProductsAsync(string query = "")
            {
                var products = string.IsNullOrWhiteSpace(query)
                    ? await _mongoService.GetProductsAsync()
                    : await _mongoService.GetProductsAsync(query);

                return _mapper.Map<List<ProductDto>>(products);

        }

        // GET BY CODE
        public async Task<ProductDto> GetProductByCodeAsync(string code)
            {
                var product = await _mongoService.GetProductByCodeAsync(code);
                return _mapper.Map<ProductDto>(product);

        }

        // ADD PRODUCT
        public async Task<ProductDto> AddProductAsync(ProductDto product)
            {
            var newProduct = _mapper.Map<Product>(product);

            AuditHelper.SetAuditFields(newProduct, GetUserId(), true);

            await _mongoService.AddProductAsync(newProduct);
            _auditService.LogAction(GetUserId(), "Created Product", $"Product Name: {newProduct.ProductName}");

            return _mapper.Map<ProductDto>(newProduct);

        }

        // UPDATE PRODUCT
        public async Task<ProductDto> UpdateProductAsync(string code, ProductDto product)
            {
            var existing = await _mongoService.GetProductByCodeAsync(code);
            if (existing == null) return null;

            // Update only allowed fields
            existing.ProductName = product.ProductName;
            existing.CategoryName = product.CategoryName;
            existing.Price = product.Price;
            existing.IsActive = product.IsActive;

            AuditHelper.SetAuditFields(existing, GetUserId(), false);

            await _mongoService.UpdateProductAsync(code, existing);
            _auditService.LogAction(GetUserId(), "Updated Product", $"Product Name: {existing.ProductName}");

            return _mapper.Map<ProductDto>(existing);

        }

        // DELETE PRODUCT
        public async Task<bool> DeleteProductAsync(string code)
            {
                var existing = await _mongoService.GetProductByCodeAsync(code);
                if (existing == null) return false;

                await _mongoService.DeleteProductAsync(code);
                _auditService.LogAction(GetUserId(), "Deleted Product", $"Product Name: {existing.ProductName}");
                return true;
            }
        }
    }