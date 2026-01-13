using TVCARE_BACKEND.enums;

namespace MINI64_BACKEND.models
{
    public class RepairOrder
    {
        public int Id { get; set; }

        // Người đặt sửa
        public string? UserId { get; set; }
        public User? User { get; set; }

        // Dịch vụ sửa
        public int RepairServiceId { get; set; }
        public RepairService? RepairService { get; set; }

        // Thông tin liên hệ
        public string? CustomerName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
  

        public string? IssueDescription { get; set; }

        public DateTime RepairDate { get; set; }

        public RepairStatus Status { get; set; } = RepairStatus.Pending;
        // Pending – Repairing – Done – Cancelled

        // Nhân viên
        public string? StaffId { get; set; }
        public User? Staff { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
