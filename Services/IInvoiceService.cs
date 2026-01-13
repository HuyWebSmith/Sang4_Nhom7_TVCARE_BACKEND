// TVCARE_BACKEND.Services/IInvoiceService.cs
namespace TVCARE_BACKEND.Services
{
    public interface IInvoiceService
    {
        // 🔥 SỬA LẠI: Phải nhận đủ 3 tham số
        Task ProcessInvoiceAsync(
            IFormFile file,
            string invoiceJson,
            int repairOrderId
        );
    }
}