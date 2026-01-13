using MINI64_BACKEND.models;
using TVCARE_BACKEND.DTOs.Product;

namespace MINI64_BACKEND.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);

        Task AddProductWithVariantsAsync(CreateProductDto dto);
        Task UpdateProductWithVariantsAsync(int productId, UpdateProductDto dto);
        Task DeleteAsync(int id);
    }
}
