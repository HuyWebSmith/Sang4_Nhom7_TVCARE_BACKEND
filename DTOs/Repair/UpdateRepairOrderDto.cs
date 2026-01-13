namespace TVCARE_BACKEND.DTOs.Repair
{
    public class UpdateRepairOrderDto
    {

        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? IssueDescription { get; set; }
        public DateTime RepairDate { get; set; }
    }
}