using Microsoft.EntityFrameworkCore;
using MINI64_BACKEND.models;
using TVCARE_BACKEND.DTOs.Product;
using TVCARE_BACKEND.Models;

namespace MINI64_BACKEND.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Variants)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
          
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddProductWithVariantsAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Image = dto.Image,
                Description = dto.Description,
         
                CategoryId = dto.CategoryId,
             
                Variants = dto.Variants.Select(v => new ProductVariant
                {
                    VariantName = v.VariantName,
                    Size = v.Size,
                    Price = v.Price,
                    Stock = v.Stock
                }).ToList()
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProductWithVariantsAsync(int productId, UpdateProductDto dto)
        {
            var product = await _context.Products
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null) return;

            product.Name = dto.Name;
            product.Image = dto.Image;
            product.Description = dto.Description;
        

            product.Variants.Clear();

            foreach (var v in dto.Variants)
            {
                product.Variants.Add(new ProductVariant
                {
                    VariantName = v.VariantName,
                    Size = v.Size,
                    Price = v.Price,
                    Stock = v.Stock
                });
            }

            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}
