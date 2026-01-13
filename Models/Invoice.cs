namespace TVCARE_BACKEND.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public int RepairOrderId { get; set; }

        public string? CustomerName { get; set; }
        public string? Phone { get; set; }
        public string? Service { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string? Email { get; set; }
        public string ImagePath { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
