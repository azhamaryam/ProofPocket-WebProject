
using ProofPocket.Models;

namespace ProofPocket.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetByUserIdAsync(string userId);

        Task<int> AddAsync(Product product);

        Task<bool> UpdateAsync(Product product);

        Task<bool> DeleteAsync(int id, string userId);
    }
}
