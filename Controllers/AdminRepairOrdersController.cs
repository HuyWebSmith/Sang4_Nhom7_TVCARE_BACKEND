using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MINI64_BACKEND.models;
using TVCARE_BACKEND.enums;

namespace TVCARE_BACKEND.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/repair-orders")]
    public class AdminRepairOrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminRepairOrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 📋 Admin xem tất cả đơn
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.RepairOrders
                .Include(x => x.User)
                .Include(x => x.RepairService)
                .Include(x => x.Staff)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Ok(orders);
        }

        // 🔄 Cập nhật trạng thái
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, RepairStatus status)
        {
            var order = await _context.RepairOrders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();

            return Ok();
        }

        // 👷 Phân công nhân viên
        [HttpPut("{id}/assign-staff")]
        public async Task<IActionResult> AssignStaff(int id, string staffId)
        {
            var order = await _context.RepairOrders.FindAsync(id);
            if (order == null) return NotFound();

            order.StaffId = staffId;
            order.Status = RepairStatus.Repairing;

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
