using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVCARE_BACKEND.DTOs.Product;
using TVCARE_BACKEND.Models;
using TVCARE_BACKEND.Repositories;

namespace TVCARE_BACKEND.Controllers
{
    [ApiController]
    [Route("api/products/{productId}/variants")]
    public class ProductVariantApiController : ControllerBase
    {
        private readonly IProductVariantRepository _variantRepo;

        public ProductVariantApiController(IProductVariantRepository variantRepo)
        {
            _variantRepo = variantRepo;
        }

        // GET variants
        [HttpGet]
        public async Task<IActionResult> GetVariants(int productId)
        {
            var variants = await _variantRepo.GetByProductIdAsync(productId);

            var result = variants.Select(v => new ProductVariantDto
            {
                Id = v.Id,
                VariantName = v.VariantName,
                Size = v.Size,
                Price = v.Price,
                Stock = v.Stock
            });

            return Ok(result);
        }

        // ADD variant
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddVariant(
            int productId,
            [FromBody] CreateProductVariantDto dto)
        {
            var variant = new ProductVariant
            {
                ProductId = productId,
                VariantName = dto.VariantName,
                Size = dto.Size,
                Price = dto.Price,
                Stock = dto.Stock
            };

            await _variantRepo.AddAsync(variant);
            return Ok();
        }

        // UPDATE variant
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVariant(
            int productId,
            int id,
            [FromBody] UpdateProductVariantDto dto)
        {
            var variants = await _variantRepo.GetByProductIdAsync(productId);
            var variant = variants.FirstOrDefault(v => v.Id == id);

            if (variant == null) return NotFound();

            variant.Price = dto.Price;
            variant.Stock = dto.Stock;
            variant.VariantName = dto.VariantName;
            variant.Size = dto.Size;
            await _variantRepo.UpdateAsync(variant);
            return NoContent();
        }

        // DELETE variant
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVariant(int id)
        {
            await _variantRepo.DeleteAsync(id);
            return NoContent();
        }
    }
}
