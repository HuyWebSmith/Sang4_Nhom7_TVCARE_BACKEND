using MINI64_BACKEND.models;
using System;
using TVCARE_BACKEND.DTOs.Invoice;
using TVCARE_BACKEND.Models;

namespace TVCARE_BACKEND.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Invoice> AddAsync(
            int repairOrderId,
            InvoiceOcrResult data,
            string imagePath)
        {
            var invoice = new Invoice
            {
                RepairOrderId = repairOrderId,
                CustomerName = data.CustomerName,
                Phone = data.Phone,
                Service = data.Service,
                TotalAmount = data.TotalAmount,
                InvoiceDate = data.InvoiceDate,
                ImagePath = imagePath
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            return invoice;
        }
    }
}
