using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINI64_BACKEND.models;
using MINI64_BACKEND.Repositories;
using TVCARE_BACKEND.DTOs.Product;
using TVCARE_BACKEND.Repositories;

namespace TVCARE_BACKEND.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductApiController : ControllerBase
    {
        private readonly IProductRepository _repo;

        public ProductApiController(IProductRepository repo)
        {
            _repo = repo;
        }

        // =========================
        // GET LIST
        // =========================
        [HttpGet]

        public async Task<IActionResult> GetProducts()
        {
            var products = await _repo.GetAllAsync();

            var result = products.Select(p => new ProductListDto
            {
                Id = p.Id,
                Name = p.Name!,
                Image = p.Image!,
                MinPrice = p.Variants.Any() ? p.Variants.Min(v => v.Price) : 0,
                Price = p.Variants.Any() ? p.Variants.Min(v => v.Price) : 0,
                Stock = p.Variants.Sum(v => v.Stock)
            });

            return Ok(result);
        }

        // =========================
        // GET DETAIL
        // =========================
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return NotFound();

            var dto = new ProductDetailDto
            {
                Id = p.Id,
                Name = p.Name!,
                Image = p.Image!,
                Description = p.Description,
              
                CategoryName = p.Category?.CategoryName,
              
                Variants = p.Variants.Select(v => new ProductVariantDto
                {
                    Id = v.Id,
                    VariantName = v.VariantName,
                    Size = v.Size,
                    Price = v.Price,
                    Stock = v.Stock
                }).ToList()
            };

            return Ok(dto);
        }

        // =========================
        // CREATE
        // =========================
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddProduct([FromBody] CreateProductDto dto)
        {
            await _repo.AddProductWithVariantsAsync(dto);
            return Ok();
        }

        // =========================
        // UPDATE
        // =========================
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            await _repo.UpdateProductWithVariantsAsync(id, dto);
            return NoContent();
        }
        // =========================
        // DELETE
        // =========================
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _repo.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            await _repo.DeleteAsync(id); // Giả sử phương thức này tên là DeleteAsync
            return NoContent();
        }
    }
}
