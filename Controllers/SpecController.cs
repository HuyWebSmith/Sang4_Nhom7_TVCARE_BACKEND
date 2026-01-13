using Microsoft.AspNetCore.Mvc;
using TVCARE_BACKEND.DTOs.Product;
using TVCARE_BACKEND.Models;
using TVCARE_BACKEND.Repositories;

namespace TVCARE_BACKEND.Controllers
{
    [ApiController]
    [Route("api/admin/specs")]
    public class SpecController : ControllerBase
    {
        private readonly ISpecRepository _repo;

        public SpecController(ISpecRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var specs = await _repo.GetAllAsync();
            return Ok(specs.Select(s => new SpecDto
            {
                Id = s.Id,
                Name = s.Name,
                Unit = s.Unit,
                ValueType = s.ValueType,
                OptionsJson = s.OptionsJson,
                IsFilterable = s.IsFilterable,
                IsRequired = s.IsRequired,
                SortOrder = s.SortOrder
            }));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var spec = await _repo.GetByIdAsync(id);
            if (spec == null) return NotFound();

            return Ok(new SpecDto
            {
                Id = spec.Id,
                Name = spec.Name,
                Unit = spec.Unit,
                ValueType = spec.ValueType,
                OptionsJson = spec.OptionsJson,
                IsFilterable = spec.IsFilterable,
                IsRequired = spec.IsRequired,
                SortOrder = spec.SortOrder
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSpecDto dto)
        {
            var spec = new Spec
            {
                Name = dto.Name,
                Unit = dto.Unit,
                ValueType = dto.ValueType,
                OptionsJson = dto.OptionsJson,
                IsFilterable = dto.IsFilterable,
                IsRequired = dto.IsRequired,
                SortOrder = dto.SortOrder
            };

            await _repo.CreateAsync(spec);
            return Ok(spec.Id);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateSpecDto dto)
        {
            var spec = await _repo.GetByIdAsync(id);
            if (spec == null) return NotFound();

            spec.Name = dto.Name;
            spec.Unit = dto.Unit;
            spec.ValueType = dto.ValueType;
            spec.OptionsJson = dto.OptionsJson;
            spec.IsFilterable = dto.IsFilterable;
            spec.IsRequired = dto.IsRequired;
            spec.SortOrder = dto.SortOrder;

            await _repo.UpdateAsync(spec);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var spec = await _repo.GetByIdAsync(id);
            if (spec == null) return NotFound();

            await _repo.DeleteAsync(spec);
            return NoContent();
        }
    }
}
