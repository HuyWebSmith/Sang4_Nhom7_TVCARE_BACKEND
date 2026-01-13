using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TVCARE_BACKEND.Services;

namespace TVCARE_BACKEND.Controllers
{
    [Authorize(Roles = "Staff")]
    [ApiController]
    [Route("api/staff/invoices")]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(
            IFormFile invoiceImage,
            [FromForm] string invoiceJson,
            int repairOrderId)
        {
            await _invoiceService.ProcessInvoiceAsync(
                invoiceImage,
                invoiceJson,
                repairOrderId
            );

            return Ok("Invoice processed");
        }
    }

}
