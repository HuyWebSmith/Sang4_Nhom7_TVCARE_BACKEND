using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TVCARE_BACKEND.DTOs.Repair;
using TVCARE_BACKEND.enums;
using TVCARE_BACKEND.Repositories;
namespace TVCARE_BACKEND.Controllers
    {
       [Authorize(Roles = "Staff")]
    [ApiController]
    [Route("api/staff/repairs")]
    public class StaffRepairController : ControllerBase
    {
        private readonly IRepairOrderRepository _repo;

        public StaffRepairController(IRepairOrderRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            return Ok(await _repo.GetPendingAsync());
        }
        [HttpGet("my")]
        public async Task<IActionResult> GetMyRepairs()
        {
            var staffId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (staffId == null) return Unauthorized();

            var orders = await _repo.GetByStaffIdAsync(staffId);
            return Ok(orders);
        }

        [HttpPost("{id}/accept")]
        public async Task<IActionResult> Accept(int id)
        {
            var staffId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = await _repo.GetByIdAsync(id);
            if (order == null) return NotFound();

            if (order.StaffId != null)
                return BadRequest("Đơn đã có nhân viên");

            order.StaffId = staffId;
            order.Status = RepairStatus.Confirmed;

            await _repo.SaveAsync();
            return Ok();
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateRepairStatusDto dto)
        {
            var staffId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = await _repo.GetByIdAsync(id);
            if (order == null || order.StaffId != staffId)
                return Forbid();

            order.Status = dto.Status;
            await _repo.SaveAsync();

            return Ok();
        }
        [HttpGet("{id}/location")]
        public async Task<IActionResult> GetRepairLocation(int id)
        {
            var staffId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = await _repo.GetByIdAsync(id);
            if (order == null) return NotFound();

            if (order.StaffId != staffId)
                return Forbid();

            if (order.Latitude == null || order.Longitude == null)
                return BadRequest("Đơn này chưa có vị trí");

            return Ok(new RepairLocationDto
            {
                Id = order.Id,
                Latitude = order.Latitude.Value,
                Longitude = order.Longitude.Value,
                Address = order.Address!,
                CustomerName = order.CustomerName,
                PhoneNumber = order.PhoneNumber
            });
        }

    }

}
