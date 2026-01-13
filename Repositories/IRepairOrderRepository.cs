using MINI64_BACKEND.models;

namespace TVCARE_BACKEND.Repositories
{
    public interface IRepairOrderRepository
    {
        Task CreateAsync(RepairOrder order);

        Task<RepairOrder?> GetByIdAsync(int id);

        Task<List<RepairOrder>> GetByUserIdAsync(string userId);
        Task<List<RepairOrder>> GetByStaffIdAsync(string staffId);

        Task UpdateAsync(RepairOrder order);
        Task<List<RepairOrder>> GetPendingAsync();


        Task SaveAsync();
    }

}
