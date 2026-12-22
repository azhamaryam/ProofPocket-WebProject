
using Microsoft.EntityFrameworkCore;
using ProofPocket.Data;
using ProofPocket.Models;

namespace ProofPocket.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public override async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _dbSet
                .Include(p => p.Category)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }

        public override async Task<Product?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetByUserIdAsync(
            string userId)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Product product)
        {
            await InsertAsync(product);

            return product.Id;
        }

        public async Task<bool> UpdateAsync(Product product)
        {
            var existing = await _dbSet.FirstOrDefaultAsync(p =>
                p.Id == product.Id &&
                p.UserId == product.UserId);

            if (existing == null)
                return false;

            existing.Name = product.Name;
            existing.CategoryId = product.CategoryId;
            existing.Brand = product.Brand;
            existing.Model = product.Model;
            existing.Store = product.Store;
            existing.Price = product.Price;
            existing.PurchaseDate = product.PurchaseDate;
            existing.WarrantyMonths = product.WarrantyMonths;
            existing.InvoiceNumber = product.InvoiceNumber;

            await SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var product = await _dbSet.FirstOrDefaultAsync(p =>
                p.Id == id &&
                p.UserId == userId);

            if (product == null)
                return false;

            _dbSet.Remove(product);

            await SaveChangesAsync();

            return true;
        }
    }
}
