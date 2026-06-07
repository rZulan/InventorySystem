using Application.Interfaces;
using Domain.Entities.Masterlist;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProductRepository(AppDbContext context) : IProductRepository
    {
        private readonly AppDbContext _context = context;

        public virtual async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Set<Product>().FindAsync(id);
        }

        public virtual async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Set<Product>().AsNoTracking().ToListAsync();
        }

        public virtual async Task AddAsync(Product entity)
        {
            await _context.Set<Product>().AddAsync(entity);
        }

        public virtual async Task UpdateAsync(Product entity)
        {
            entity.DateUpdated = DateTime.UtcNow;
            _context.Set<Product>().Update(entity);
        }

        public virtual async Task DeleteAsync(Product entity)
        {
            _context.Set<Product>().Remove(entity);
        }

        public virtual async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
