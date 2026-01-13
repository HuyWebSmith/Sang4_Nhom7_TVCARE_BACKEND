namespace TVCARE_BACKEND.enums
{
    public enum RepairStatus
    {

        Pending = 0,     // User đặt lịch
        Confirmed = 1,   // Staff nhận đơn
        Repairing = 2,   // Đang sửa
        Done = 3,        // Hoàn thành
        Cancelled = 4    // Huỷ
    }
}
