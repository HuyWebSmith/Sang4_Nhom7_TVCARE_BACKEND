using TVCARE_BACKEND.DTOs.Invoice;
using TVCARE_BACKEND.Models;

namespace TVCARE_BACKEND.Repositories
{
    public interface IInvoiceRepository
    {
        Task<Invoice> AddAsync(
       int repairOrderId,
       InvoiceOcrResult data,
       string imagePath
   );

     
    }

}
