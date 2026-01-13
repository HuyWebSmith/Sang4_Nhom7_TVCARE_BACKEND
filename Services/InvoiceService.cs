using System.Text.Json;
using TVCARE_BACKEND.DTOs.Invoice;
using TVCARE_BACKEND.Repositories;


namespace TVCARE_BACKEND.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IFileService _fileService;
        private readonly IInvoiceRepository _invoiceRepo;
        private readonly IEmailService _emailService;

        public InvoiceService(
            IFileService fileService,
            IInvoiceRepository invoiceRepo,
            IEmailService emailService)
        {
            _fileService = fileService;
            _invoiceRepo = invoiceRepo;
            _emailService = emailService;
        }

        // 🔥 SỬA CHỮ KÝ HÀM
        public async Task ProcessInvoiceAsync(
            IFormFile file,
            string invoiceJson,
            int repairOrderId)
        {
            // 1️⃣ Lưu ảnh
            var imagePath = await _fileService.SaveInvoiceAsync(file);

            // 2️⃣ Parse JSON từ Flutter OCR
            var invoiceData = JsonSerializer.Deserialize<InvoiceOcrResult>(
                invoiceJson,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            ) ?? throw new Exception("Invalid invoice JSON");

            // 3️⃣ Lưu DB (Status = Pending)
            var invoice = await _invoiceRepo.AddAsync(
                repairOrderId,
                invoiceData,
                imagePath
            );

            // 4️⃣ KHÔNG gửi email ở đây
            // Admin duyệt xong mới gửi
        }

       
    }
}
