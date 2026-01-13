using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MINI64_BACKEND.models;

namespace TVCARE_BACKEND.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/users")]
    public class AdminUserController : ControllerBase
    {
        private readonly UserManager<User> _userManager;

        public AdminUserController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        // GET: api/admin/users?role=Staff&page=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] string role = "Staff", [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            // Lấy danh sách users thuộc Role được chỉ định
            var usersInRole = await _userManager.GetUsersInRoleAsync(role);

            var totalCount = usersInRole.Count;
            var items = usersInRole
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    // IdentityUser mặc định dùng LockoutEnd để xác định khóa
                    IsLocked = u.LockoutEnd != null && u.LockoutEnd > DateTimeOffset.UtcNow,
                    ProcessedOrders = 0 // Bạn có thể tính toán từ bảng RepairRequests nếu có
                })
                .ToList();

            return Ok(new
            {
                items = items,
                totalCount = totalCount
            });
        }

        // POST: api/admin/users/{id}/lock
        [HttpPost("{id}/lock")]
        public async Task<IActionResult> LockUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Khóa tài khoản trong 100 năm
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
            return Ok();
        }

        // POST: api/admin/users/{id}/unlock
        [HttpPost("{id}/unlock")]
        public async Task<IActionResult> UnlockUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Hủy khóa tài khoản
            await _userManager.SetLockoutEndDateAsync(user, null);
            return Ok();
        }
    }
}