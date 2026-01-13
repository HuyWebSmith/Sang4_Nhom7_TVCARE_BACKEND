using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MINI64_BACKEND.models;

namespace TVCARE_BACKEND.Controllers
{
    
    [ApiController]
    [Route("api/admin/repair-services")]
    public class AdminRepairServiceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminRepairServiceController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(RepairService service)
        {
            _context.RepairServices.Add(service);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Lấy toàn bộ danh sách từ bảng RepairServices trong Database
            var services = await _context.RepairServices.ToListAsync();
            return Ok(services);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/toggle")]
        public async Task<IActionResult> Toggle(int id)
        {
            var service = await _context.RepairServices.FindAsync(id);
            if (service == null) return NotFound();

            service.IsActive = !service.IsActive;
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
