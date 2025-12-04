using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SidhiApi.DTOs.Category;
using SidhiApi.Services.Interfaces;

namespace SidhiApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService Categoryservice)
        {
            _service = Categoryservice;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            return Ok(await _service.GetCategoriesAsync());
        }

        // GET: api/categories/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(string id)
        {
            return Ok(await _service.GetCategoryAsync(id));
        }

        // POST: api/categories
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> AddCategory([FromBody] CreateCategoryDto dto)
        {
            return Ok(await _service.AddCategoryAsync(dto));
        }

        // PUT: api/categories/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateCategory(string id, [FromBody] CategoryDto dto)
        {
            return Ok(await _service.UpdateCategoryAsync(id, dto));
        }

        // DELETE: api/categories/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCategory(string id)
        {
            return Ok(await _service.DeleteCategoryAsync(id));
        }
    }
}
