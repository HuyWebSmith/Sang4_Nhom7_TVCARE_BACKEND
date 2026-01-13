using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVCARE_BACKEND.Models;
using TVCARE_BACKEND.Repositories;

namespace TVCARE_BACKEND.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryApiController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryApiController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // ==========================
        // USER + ADMIN
        // GET: api/CategoryApi
        // ==========================
        [Authorize] // hoặc [AllowAnonymous] nếu muốn public
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return Ok(categories);
        }

        // ==========================
        // ADMIN
        // POST: api/CategoryApi
        // ==========================
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] Category category)
        {
            if (category == null)
                return BadRequest();

            await _categoryRepository.AddAsync(category);
            return Ok(category);
        }

        // ==========================
        // ADMIN
        // PUT: api/CategoryApi/5
        // ==========================
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] Category category)
        {
            if (id != category.Id)
                return BadRequest("ID mismatch");

            await _categoryRepository.UpdateAsync(category);
            return NoContent();
        }

        // ==========================
        // ADMIN
        // DELETE: api/CategoryApi/5
        // ==========================
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _categoryRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
