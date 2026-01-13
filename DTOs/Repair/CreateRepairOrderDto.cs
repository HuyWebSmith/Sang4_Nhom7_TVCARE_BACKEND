namespace TVCARE_BACKEND.DTOs.Repair
{
    public class CreateRepairOrderDto
    {
        public int RepairServiceId { get; set; }
        public string CustomerName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Address { get; set; } = null!;
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
     
        public string? IssueDescription { get; set; }
        public DateTime RepairDate { get; set; }
    }
}
