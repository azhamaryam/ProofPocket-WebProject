
namespace ProofPocket.Repositories
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<T?> GetByIdAsync(int id);

        Task InsertAsync(T entity);

        Task UpdateEntityAsync(T entity);

        Task DeleteEntityAsync(int id);

        Task SaveChangesAsync();
    }
}
