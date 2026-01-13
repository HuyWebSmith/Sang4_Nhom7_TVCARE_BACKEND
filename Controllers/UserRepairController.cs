using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINI64_BACKEND.models;
using System.Security.Claims;
using TVCARE_BACKEND.DTOs.Repair;
using TVCARE_BACKEND.enums;
using TVCARE_BACKEND.Repositories;

namespace TVCARE_BACKEND.Controllers
{
    [Authorize(Roles = "User")]
    [ApiController]
    [Route("api/user/repairs")]
    public class UserRepairController : ControllerBase
    {
        private readonly IRepairOrderRepository _repo;

        public UserRepairController(IRepairOrderRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRepairOrderDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var order = new RepairOrder
            {
                UserId = userId,
                RepairServiceId = dto.RepairServiceId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                CustomerName = dto.CustomerName,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Address = dto.Address,

                IssueDescription = dto.IssueDescription,
                RepairDate = dto.RepairDate,
                Status = RepairStatus.Pending,
                CreatedAt = DateTime.Now
            };

            await _repo.CreateAsync(order);
            return Ok(order);
        }
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var orders = await _repo.GetByUserIdAsync(userId);
            return Ok(orders);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateRepairOrderDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = await _repo.GetByIdAsync(id);

            if (order == null || order.UserId != userId) return NotFound();
            if (order.Status != RepairStatus.Pending)
                return BadRequest("Không thể sửa đơn đã xử lý");

            order.PhoneNumber = dto.PhoneNumber;
            order.Address = dto.Address;
            order.IssueDescription = dto.IssueDescription;
            order.RepairDate = dto.RepairDate;

            await _repo.UpdateAsync(order);
            return Ok(order);
        }
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var order = await _repo.GetByIdAsync(id);

            if (order == null || order.UserId != userId) return NotFound();
            if (order.Status != RepairStatus.Pending)
                return BadRequest("Không thể hủy đơn đã xử lý");

            order.Status = RepairStatus.Cancelled;
            await _repo.UpdateAsync(order);

            return Ok();
        }

    }

}
