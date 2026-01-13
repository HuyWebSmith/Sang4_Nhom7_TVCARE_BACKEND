using TVCARE_BACKEND.Models;

namespace TVCARE_BACKEND.Repositories
{
    public interface IProductVariantRepository
    {
        Task<IEnumerable<ProductVariant>> GetByProductIdAsync(int productId);
        Task AddAsync(ProductVariant variant);
        Task UpdateAsync(ProductVariant variant);
        Task DeleteAsync(int id);
    }
}
