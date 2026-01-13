namespace TVCARE_BACKEND.DTOs.Invoice
{
    public class InvoiceOcrResult
    {
        public string? CustomerName { get; set; }
        public string? Phone { get; set; }
        public string? Service { get; set; }
        public string? Email { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime? InvoiceDate { get; set; }
    }
}
