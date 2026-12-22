using System.Data;
using Dapper;
using ProofPocket.Models;

namespace ProofPocket.Repositories
{
    /// <summary>
    /// Focused examples of Dapper's common query/command APIs.
    /// All values are passed as parameters (never concatenated into SQL).
    /// </summary>
    public class DapperExamplesRepository
    {
        private readonly IDbConnection _connection;
        public DapperExamplesRepository(IDbConnection connection) => _connection = connection;

        public IEnumerable<Product> GetProducts(string userId)
        {
            const string sql = "SELECT * FROM Products WHERE UserId = @UserId";
            return _connection.Query<Product>(sql, new { UserId = userId });
        }

        public Task<IEnumerable<Product>> GetProductsAsync(string userId)
        {
            const string sql = "SELECT * FROM Products WHERE UserId = @UserId";
            return _connection.QueryAsync<Product>(sql, new { UserId = userId });
        }

        public Task<Product?> GetProductAsync(int id, string userId)
        {
            const string sql = "SELECT TOP (1) * FROM Products WHERE Id = @Id AND UserId = @UserId";
            return _connection.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id, UserId = userId });
        }

        public Task<int> UpdatePriceAsync(int id, string userId, decimal price)
        {
            const string sql = "UPDATE Products SET Price = @Price WHERE Id = @Id AND UserId = @UserId";
            return _connection.ExecuteAsync(sql, new { Id = id, UserId = userId, Price = price });
        }
    }
}
