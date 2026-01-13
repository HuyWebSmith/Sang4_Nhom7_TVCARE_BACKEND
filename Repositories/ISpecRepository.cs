using TVCARE_BACKEND.Models;

namespace TVCARE_BACKEND.Repositories
{
    public interface ISpecRepository
    {
        Task<List<Spec>> GetAllAsync();
        Task<Spec?> GetByIdAsync(int id);
        Task<Spec> CreateAsync(Spec spec);
        Task UpdateAsync(Spec spec);
        Task DeleteAsync(Spec spec);

    }
}
