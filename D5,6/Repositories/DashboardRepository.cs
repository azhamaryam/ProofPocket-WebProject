using System.Data;
using Dapper;
using Microsoft.Extensions.Caching.Memory;
using ProofPocket.ViewModels;

namespace ProofPocket.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly IDbConnection _connection;
        private readonly IMemoryCache _cache;

        private static readonly TimeSpan CacheDuration =
            TimeSpan.FromMinutes(5);

        public DashboardRepository(
            IDbConnection connection,
            IMemoryCache cache)
        {
            _connection = connection;
            _cache = cache;
        }

        public async Task<DashboardStatsViewModel> GetUserStatsAsync(
            string userId)
        {
            string cacheKey = "UserDashboardStats_" + userId;

            var stats = await _cache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow =
                        CacheDuration;

                    const string sql = @"
                        SELECT
                            COUNT(*) AS TotalProducts,

                            COALESCE(SUM(CASE
                                WHEN DATEADD(MONTH, WarrantyMonths, PurchaseDate)
                                     >= CAST(GETDATE() AS DATE)
                                THEN 1 ELSE 0
                            END), 0) AS ActiveWarranties,

                            COALESCE(SUM(CASE
                                WHEN DATEADD(MONTH, WarrantyMonths, PurchaseDate)
                                     BETWEEN CAST(GETDATE() AS DATE)
                                     AND DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
                                THEN 1 ELSE 0
                            END), 0) AS ExpiringSoon,

                            COALESCE(SUM(CASE
                                WHEN DATEADD(MONTH, WarrantyMonths, PurchaseDate)
                                     < CAST(GETDATE() AS DATE)
                                THEN 1 ELSE 0
                            END), 0) AS ExpiredWarranties

                        FROM Products
                        WHERE UserId = @UserId";

                    return await _connection
                        .QuerySingleAsync<DashboardStatsViewModel>(
                            sql,
                            new { UserId = userId });
                });

            return stats ?? new DashboardStatsViewModel();
        }

        public async Task<DashboardStatsViewModel> GetAdminStatsAsync()
        {
            const string cacheKey = "AdminDashboardStats";

            var stats = await _cache.GetOrCreateAsync(
                cacheKey,
                async entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow =
                        CacheDuration;

                    const string sql = @"
                        SELECT
                            (SELECT COUNT(*)
                             FROM AspNetUsers u
                             INNER JOIN AspNetUserRoles ur
                                ON u.Id = ur.UserId
                             INNER JOIN AspNetRoles r
                                ON ur.RoleId = r.Id
                             WHERE r.Name = 'User') AS TotalUsers,

                            (SELECT COUNT(*) FROM Categories)
                                AS TotalCategories,

                            (SELECT COUNT(*) FROM Products)
                                AS TotalProducts,

                            (SELECT COUNT(*)
                             FROM Products
                             WHERE DATEADD(MONTH, WarrantyMonths, PurchaseDate)
                                   >= CAST(GETDATE() AS DATE)
                            ) AS ActiveWarranties";

                    return await _connection
                        .QuerySingleAsync<DashboardStatsViewModel>(sql);
                });

            return stats ?? new DashboardStatsViewModel();
        }
    }
}