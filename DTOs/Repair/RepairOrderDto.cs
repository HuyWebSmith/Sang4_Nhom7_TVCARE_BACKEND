namespace TVCARE_BACKEND.DTOs.Repair
{
    public class RepairOrderDto
    {
        public int Id { get; set; }
        public string ServiceName { get; set; } = null!;
        public decimal EstimatedPrice { get; set; }
        public DateTime RepairDate { get; set; }
        public string Status { get; set; } = null!;
        public int? StaffId { get; set; }
    }
}
