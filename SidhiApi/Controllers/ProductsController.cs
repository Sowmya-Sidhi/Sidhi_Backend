using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SidhiApi.DTOs.Product;
using SidhiApi.Models;
using SidhiApi.Services.Interfaces;

//API calls for GET ALL,GET BY CODE,POST,PUT,DELETE Products
namespace SidhiApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetProductsAsync();
            return Ok(products);
        }


        // GET: api/products/{code}
        [HttpGet("{code}")]
        public async Task<IActionResult> GetProduct(string code)
        {
            var product = await _productService.GetProductByCodeAsync(code);
            if (product == null) return NotFound();
            return Ok(product);
        }


        // POST: api/products
        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Staff")]
        public async Task<IActionResult> AddProduct([FromBody] ProductDto product)
        {
            var created = await _productService.AddProductAsync(product);
            return Ok(created);
        }



        // PUT: api/products/{code}
        [HttpPut("{code}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateProduct(string code, [FromBody] ProductDto product)
        {
            var updated = await _productService.UpdateProductAsync(code, product);
            if (updated == null) return NotFound();
            return Ok(updated);
        }


        // DELETE: api/products/{code}
        [HttpDelete("{code}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(string code)
        {
            var deleted = await _productService.DeleteProductAsync(code);
            if (!deleted) return NotFound();
            return Ok($"Product with code {code} deleted.");
        }
    }
}
