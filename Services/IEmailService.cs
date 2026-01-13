using TVCARE_BACKEND.Models;

namespace TVCARE_BACKEND.Services
{
    public interface IEmailService
    {
        Task SendInvoiceAsync(string email, Invoice invoice);
    }
}
