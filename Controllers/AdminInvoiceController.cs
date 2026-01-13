using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MINI64_BACKEND.models; // Namespace chứa ApplicationDbContext
using TVCARE_BACKEND.Models;  // Namespace chứa Invoice, RepairOrder
using TVCARE_BACKEND.Services; // Namespace chứa IEmailService
using System.Linq;
using System.Threading.Tasks;

namespace TVCARE_BACKEND.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin/invoices")] // <-- ĐÂY LÀ ĐƯỜNG DẪN MÀ FRONTEND ĐANG GỌI
    public class AdminInvoiceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        // Nhận DbContext và EmailService thông qua Dependency Injection
        public AdminInvoiceController(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: /api/admin/invoices
        // API để lấy danh sách hóa đơn mà frontend đang cần
        [HttpGet]
        public async Task<IActionResult> GetInvoices()
        {
            // Lấy tất cả hóa đơn và sắp xếp theo ngày tạo mới nhất
            var invoices = await _context.Invoices
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            return Ok(invoices);
        }

        // POST: /api/admin/invoices/{invoiceId}/approve
        // API để duyệt và gửi email hóa đơn
        [HttpPost("{invoiceId}/approve")]
        public async Task<IActionResult> ApproveAndSendEmail(int invoiceId)
        {

            var invoice = await _context.Invoices.FindAsync(invoiceId);
            if (invoice == null)
            {
                return NotFound("Không tìm thấy hóa đơn.");
            }
            if (string.IsNullOrEmpty(invoice.Email))
            {
                return BadRequest("Hóa đơn này không có email của khách hàng.");
            }


            // Gọi service để gửi email
            await _emailService.SendInvoiceAsync(invoice.Email, invoice);


            // (Tùy chọn) Bạn có thể thêm logic để cập nhật trạng thái hóa đơn thành "Đã duyệt"
            // và xóa nó khỏi danh sách chờ duyệt ở lần tải sau.

            return Ok(new { message = "Hóa đơn đã được duyệt và email đã được gửi." });
        }
    }
}