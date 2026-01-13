namespace TVCARE_BACKEND.Services
{
    public interface IFileService
    {
        Task<string> SaveInvoiceAsync(IFormFile file);
    }
}
