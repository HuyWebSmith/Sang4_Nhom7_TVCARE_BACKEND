using Microsoft.EntityFrameworkCore;
using MINI64_BACKEND.models;
using System;
using System.Text.Json;
using TVCARE_BACKEND.DTOs.Product;
using TVCARE_BACKEND.enums;
using TVCARE_BACKEND.Models;

namespace TVCARE_BACKEND.Repositories
{
    public class ProductSpecRepository : IProductSpecRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductSpecRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductSpec>> GetByProductIdAsync(int productId)
        {
            return await _context.ProductSpecs
                .Include(x => x.Spec)
                .Where(x => x.ProductId == productId)
                .OrderBy(x => x.Spec.SortOrder)
                .ToListAsync();
        }

        public async Task AddSpecsAsync(int productId, List<CreateProductSpecDto> specs)
        {
            foreach (var item in specs)
            {
                ValidateSpec(item.SpecId, item.Value);

                _context.ProductSpecs.Add(new ProductSpec
                {
                    ProductId = productId,
                    SpecId = item.SpecId,
                    Value = item.Value
                });
            }
            await _context.SaveChangesAsync();
        }

        public async Task UpdateSpecAsync(int productSpecId, string value)
        {
            var ps = await _context.ProductSpecs
                .Include(x => x.Spec)
                .FirstOrDefaultAsync(x => x.Id == productSpecId);

            if (ps == null)
                throw new Exception("Spec không tồn tại");

            ValidateSpec(ps.SpecId, value);
            ps.Value = value;

            await _context.SaveChangesAsync();
        }
        public async Task CloneSpecsAsync(int fromProductId, int toProductId)
        {
            var oldSpecs = await _context.ProductSpecs
                .Where(x => x.ProductId == toProductId)
                .ToListAsync();

            if (oldSpecs.Any())
                _context.ProductSpecs.RemoveRange(oldSpecs);

            var sourceSpecs = await _context.ProductSpecs
                .Where(x => x.ProductId == fromProductId)
                .ToListAsync();

            if (!sourceSpecs.Any())
                return;

            var clonedSpecs = sourceSpecs.Select(x => new ProductSpec
            {
                ProductId = toProductId,
                SpecId = x.SpecId,
                Value = x.Value
            }).ToList();

            await _context.ProductSpecs.AddRangeAsync(clonedSpecs);
            await _context.SaveChangesAsync();
        }


        public async Task DeleteSpecAsync(int productSpecId)
        {
            var ps = await _context.ProductSpecs.FindAsync(productSpecId);
            if (ps == null)
                throw new Exception("Spec không tồn tại");

            _context.ProductSpecs.Remove(ps);
            await _context.SaveChangesAsync();
        }

        // 🔐 Validate theo ValueType
        private void ValidateSpec(int specId, string value)
        {
            var spec = _context.Specs.Find(specId);
            if (spec == null)
                throw new Exception("Spec không tồn tại");

            switch (spec.ValueType)
            {
                case SpecValueType.Number:
                    if (!decimal.TryParse(value, out _))
                        throw new Exception($"{spec.Name} phải là số");
                    break;

                case SpecValueType.Boolean:
                    if (!bool.TryParse(value, out _))
                        throw new Exception($"{spec.Name} phải true/false");
                    break;

                case SpecValueType.Select:
                    var options = JsonSerializer.Deserialize<List<string>>(spec.OptionsJson ?? "[]");
                    if (!options.Contains(value))
                        throw new Exception($"{spec.Name} không hợp lệ");
                    break;
            }
        }
    }

}
