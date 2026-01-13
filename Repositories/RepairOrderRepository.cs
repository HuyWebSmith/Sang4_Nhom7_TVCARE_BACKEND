using Microsoft.EntityFrameworkCore;
using MINI64_BACKEND.models;
using TVCARE_BACKEND.enums;

namespace TVCARE_BACKEND.Repositories
{
    public class RepairOrderRepository : IRepairOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public RepairOrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(RepairOrder order)
        {
            _context.RepairOrders.Add(order);
            await _context.SaveChangesAsync();
        }

        public async Task<RepairOrder?> GetByIdAsync(int id)
        {
            return await _context.RepairOrders
                .Include(x => x.RepairService)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<List<RepairOrder>> GetByStaffIdAsync(string staffId)
        {
            return await _context.RepairOrders
                .Include(o => o.User)
                .Include(o => o.RepairService)
                .Where(o => o.StaffId == staffId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<RepairOrder>> GetByUserIdAsync(string userId)
        {
            return await _context.RepairOrders
                .Include(x => x.RepairService)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task UpdateAsync(RepairOrder order)
        {
            _context.RepairOrders.Update(order);
            await _context.SaveChangesAsync();
        }
        public async Task<List<RepairOrder>> GetPendingAsync()
        {
            return await _context.RepairOrders
                .Include(x => x.RepairService)
                .Include(o => o.User)
                .Where(x => x.Status == RepairStatus.Pending && x.StaffId == null)
                .OrderBy(x => x.RepairDate)
                .ToListAsync();
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }

}
