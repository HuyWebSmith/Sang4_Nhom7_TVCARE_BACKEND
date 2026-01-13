namespace MINI64_BACKEND.models
{
    public class RepairService
    {
        public int Id { get; set; }
        public string ServiceName { get; set; } = null!;
        public decimal EstimatedPrice { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
