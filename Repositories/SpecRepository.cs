using Microsoft.EntityFrameworkCore;
using MINI64_BACKEND.models;
using System;
using TVCARE_BACKEND.Models;

namespace TVCARE_BACKEND.Repositories
{
    public class SpecRepository : ISpecRepository
    {
        private readonly ApplicationDbContext _context;

        public SpecRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Spec>> GetAllAsync()
        {
            return await _context.Specs
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
        }

        public async Task<Spec?> GetByIdAsync(int id)
        {
            return await _context.Specs.FindAsync(id);
        }

        public async Task<Spec> CreateAsync(Spec spec)
        {
            _context.Specs.Add(spec);
            await _context.SaveChangesAsync();
            return spec;
        }

        public async Task UpdateAsync(Spec spec)
        {
            _context.Specs.Update(spec);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Spec spec)
        {
            _context.Specs.Remove(spec);
            await _context.SaveChangesAsync();
        }
    }
}
