
using Microsoft.EntityFrameworkCore;
using ProofPocket.Data;
using ProofPocket.Models;

namespace ProofPocket.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public override async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _dbSet
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Category category)
        {
            await InsertAsync(category);

            return category.Id;
        }

        public async Task<bool> UpdateAsync(Category category)
        {
            var existing = await GetByIdAsync(category.Id);

            if (existing == null)
                return false;

            existing.Name = category.Name;
            existing.Description = category.Description;

            await SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await GetByIdAsync(id);

            if (category == null)
                return false;

            _dbSet.Remove(category);

            await SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsByNameAsync(
            string name,
            int? excludeId = null)
        {
            return await _dbSet.AnyAsync(c =>
                c.Name.ToLower() == name.ToLower() &&
                (excludeId == null || c.Id != excludeId));
        }

        public async Task<bool> HasProductsAsync(int categoryId)
        {
            return await _context.Products
                .AnyAsync(p => p.CategoryId == categoryId);
        }
    }
}
