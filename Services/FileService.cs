namespace TVCARE_BACKEND.Services
{
    public class FileService : IFileService
    {
        public async Task<string> SaveInvoiceAsync(IFormFile file)
        {
            var folder = Path.Combine("uploads", "invoices");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var path = Path.Combine(folder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return path;
        }
    }
}
