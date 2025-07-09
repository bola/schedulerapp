using Dapper;
using WellnessSpa.Core.Entities.Inventory;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class ProductRepository : BaseRepository<Product>
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ProductRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Products")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "ProductId";

        public async Task<IEnumerable<Product>> GetAllProductsAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT p.*, s.Name as SupplierName,
                       i.CurrentStock, i.AvailableStock, i.ReservedStock, i.ReorderLevel
                FROM Products p
                LEFT JOIN Suppliers s ON p.SupplierId = s.SupplierId
                LEFT JOIN Inventory i ON p.ProductId = i.ProductId
                WHERE p.TenantId = @TenantId AND p.Status > 0 AND p.IsActive = 1
                ORDER BY p.Name";

            return await connection.QueryAsync<Product>(sql, new { TenantId = tenantId });
        }

        public async Task<Product?> GetBySkuAsync(string sku, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT p.*, s.Name as SupplierName,
                       i.CurrentStock, i.AvailableStock, i.ReservedStock, i.ReorderLevel
                FROM Products p
                LEFT JOIN Suppliers s ON p.SupplierId = s.SupplierId
                LEFT JOIN Inventory i ON p.ProductId = i.ProductId
                WHERE p.SKU = @SKU AND p.TenantId = @TenantId AND p.Status > 0";

            return await connection.QuerySingleOrDefaultAsync<Product>(sql, new { SKU = sku, TenantId = tenantId });
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT p.*, s.Name as SupplierName,
                       i.CurrentStock, i.AvailableStock, i.ReservedStock, i.ReorderLevel
                FROM Products p
                LEFT JOIN Suppliers s ON p.SupplierId = s.SupplierId
                LEFT JOIN Inventory i ON p.ProductId = i.ProductId
                WHERE p.TenantId = @TenantId 
                    AND p.Status > 0 
                    AND p.IsActive = 1
                    AND (p.Name LIKE @SearchTerm 
                         OR p.Description LIKE @SearchTerm 
                         OR p.SKU LIKE @SearchTerm
                         OR p.Category LIKE @SearchTerm
                         OR p.Brand LIKE @SearchTerm)
                ORDER BY p.Name";

            var searchPattern = $"%{searchTerm}%";
            return await connection.QueryAsync<Product>(sql, new { TenantId = tenantId, SearchTerm = searchPattern });
        }
    }
}