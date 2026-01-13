using Microsoft.AspNetCore.Mvc;
using TVCARE_BACKEND.DTOs.Product;
using TVCARE_BACKEND.Repositories;

namespace TVCARE_BACKEND.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductSpecController : ControllerBase
    {
        private readonly IProductSpecRepository _repo;

        public ProductSpecController(IProductSpecRepository repo)
        {
            _repo = repo;
        }

        // GET: api/products/{id}/specs
        [HttpGet("{id}/specs")]
        public async Task<IActionResult> GetSpecs(int id)
        {
            var data = await _repo.GetByProductIdAsync(id);
            return Ok(data.Select(x => new
            {
                productSpecId = x.Id,
                specId = x.SpecId,
                name = x.Spec.Name,
                value = x.Value,
                unit = x.Spec.Unit,
                valueType = x.Spec.ValueType
            }));
        }

        // POST: api/products/{id}/specs
        [HttpPost("{id}/specs")]
        public async Task<IActionResult> AddSpecs(
            int id,
            [FromBody] List<CreateProductSpecDto> specs)
        {
            await _repo.AddSpecsAsync(id, specs);
            return Ok("Thêm thông số thành công");
        }

        // PUT: api/products/specs/{productSpecId}
        [HttpPut("specs/{productSpecId}")]
        public async Task<IActionResult> UpdateSpec(
            int productSpecId,
            [FromBody] UpdateProductSpecDto dto)
        {
            await _repo.UpdateSpecAsync(productSpecId, dto.Value);
            return Ok("Cập nhật thông số thành công");
        }

        // DELETE: api/products/specs/{productSpecId}
        [HttpDelete("specs/{productSpecId}")]
        public async Task<IActionResult> DeleteSpec(int productSpecId)
        {
            await _repo.DeleteSpecAsync(productSpecId);
            return Ok("Xóa thông số thành công");
        }

        [HttpPost("{fromProductId}/clone-specs/{toProductId}")]
        public async Task<IActionResult> CloneSpecs(int fromProductId, int toProductId)
        {
            await _repo.CloneSpecsAsync(fromProductId, toProductId);
            return Ok();
        }

    }

}
