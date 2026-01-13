using TVCARE_BACKEND.DTOs.Product;
using TVCARE_BACKEND.Models;

namespace TVCARE_BACKEND.Repositories
{
    public interface IProductSpecRepository
    {
        Task<List<ProductSpec>> GetByProductIdAsync(int productId);
        Task AddSpecsAsync(int productId, List<CreateProductSpecDto> specs);
        Task UpdateSpecAsync(int productSpecId, string value);
        Task DeleteSpecAsync(int productSpecId);
        Task CloneSpecsAsync(int fromProductId, int toProductId);
    }
}
