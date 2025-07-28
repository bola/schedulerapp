using Dapper;
using WellnessSpa.Core.Entities.Inventory;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class InventoryRepository : BaseRepository<Inventory>, IInventoryRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public InventoryRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "Inventory")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "InventoryId";

        // Override base repository methods to use IDbConnectionFactory pattern
        public override async Task<Inventory> CreateAsync(Inventory entity)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                INSERT INTO Inventory (ProductId, TenantId, CurrentStock, AvailableStock, ReservedStock, ReorderLevel, Status, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                OUTPUT INSERTED.*
                VALUES (@ProductId, @TenantId, @CurrentStock, @AvailableStock, @ReservedStock, @ReorderLevel, @Status, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)";

            return await connection.QuerySingleAsync<Inventory>(sql, entity);
        }

        public override async Task<Inventory?> GetByIdAsync(int id, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT i.*, p.Name as ProductName, p.SKU as ProductSKU
                FROM Inventory i
                INNER JOIN Products p ON i.ProductId = p.ProductId
                WHERE i.InventoryId = @Id AND i.TenantId = @TenantId AND i.Status > 0";

            return await connection.QuerySingleOrDefaultAsync<Inventory>(sql, new { Id = id, TenantId = tenantId });
        }

        public override async Task<bool> UpdateAsync(Inventory entity)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE Inventory 
                SET ProductId = @ProductId,
                    CurrentStock = @CurrentStock,
                    AvailableStock = @AvailableStock,
                    ReservedStock = @ReservedStock,
                    ReorderLevel = @ReorderLevel,
                    Status = @Status,
                    ModifiedOn = @ModifiedOn,
                    ModifiedBy = @ModifiedBy
                WHERE InventoryId = @InventoryId AND TenantId = @TenantId";

            var rowsAffected = await connection.ExecuteAsync(sql, entity);
            return rowsAffected > 0;
        }

        public override async Task<bool> DeleteAsync(int id, int tenantId, string modifiedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE Inventory 
                SET Status = 0, ModifiedOn = @ModifiedOn, ModifiedBy = @ModifiedBy
                WHERE InventoryId = @Id AND TenantId = @TenantId";

            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                Id = id, 
                TenantId = tenantId, 
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy 
            });
            return rowsAffected > 0;
        }

        public override async Task<bool> SoftDeleteAsync(int id, int tenantId, string modifiedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE Inventory 
                SET Status = 0, ModifiedOn = @ModifiedOn, ModifiedBy = @ModifiedBy
                WHERE InventoryId = @Id AND TenantId = @TenantId";

            var rowsAffected = await connection.ExecuteAsync(sql, new { 
                Id = id, 
                TenantId = tenantId, 
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = modifiedBy 
            });
            return rowsAffected > 0;
        }

        public override async Task<IEnumerable<Inventory>> GetPagedAsync(int tenantId, int page, int size)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var offset = (page - 1) * size;
            var sql = @"
                SELECT i.*, p.Name as ProductName, p.SKU as ProductSKU
                FROM Inventory i
                INNER JOIN Products p ON i.ProductId = p.ProductId
                WHERE i.TenantId = @TenantId AND i.Status > 0
                ORDER BY i.InventoryId
                OFFSET @Offset ROWS
                FETCH NEXT @Size ROWS ONLY";

            return await connection.QueryAsync<Inventory>(sql, new { TenantId = tenantId, Offset = offset, Size = size });
        }

        public override async Task<IEnumerable<Inventory>> FindAsync(Func<Inventory, bool> predicate, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT i.*, p.Name as ProductName, p.SKU as ProductSKU
                FROM Inventory i
                INNER JOIN Products p ON i.ProductId = p.ProductId
                WHERE i.TenantId = @TenantId AND i.Status > 0";

            var allEntities = await connection.QueryAsync<Inventory>(sql, new { TenantId = tenantId });
            return allEntities.Where(predicate);
        }

        public override async Task<bool> ExistsAsync(int id, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT COUNT(1) FROM Inventory 
                WHERE InventoryId = @Id AND TenantId = @TenantId AND Status > 0";

            var count = await connection.QuerySingleAsync<int>(sql, new { Id = id, TenantId = tenantId });
            return count > 0;
        }

        public override async Task<int> CountAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT COUNT(*) FROM Inventory 
                WHERE TenantId = @TenantId AND Status > 0";

            return await connection.QuerySingleAsync<int>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Inventory>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT i.*, p.Name as ProductName, p.SKU as ProductSKU
                FROM Inventory i
                INNER JOIN Products p ON i.ProductId = p.ProductId
                WHERE i.TenantId = @TenantId AND i.Status > 0
                ORDER BY p.Name";

            return await connection.QueryAsync<Inventory>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Inventory>> GetLowStockItemsAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT i.*, p.Name as ProductName, p.SKU as ProductSKU
                FROM Inventory i
                INNER JOIN Products p ON i.ProductId = p.ProductId
                WHERE i.TenantId = @TenantId 
                    AND i.Status > 0 
                    AND i.CurrentStock <= i.ReorderLevel
                ORDER BY i.CurrentStock, p.Name";

            return await connection.QueryAsync<Inventory>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Inventory>> GetByProductIdAsync(int tenantId, int productId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT i.*, p.Name as ProductName, p.SKU as ProductSKU
                FROM Inventory i
                INNER JOIN Products p ON i.ProductId = p.ProductId
                WHERE i.ProductId = @ProductId 
                    AND i.TenantId = @TenantId 
                    AND i.Status > 0";

            return await connection.QueryAsync<Inventory>(sql, new { ProductId = productId, TenantId = tenantId });
        }

        public async Task<IEnumerable<Inventory>> GetByCategoryAsync(int tenantId, int categoryId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT i.*, p.Name as ProductName, p.SKU as ProductSKU, p.Category
                FROM Inventory i
                INNER JOIN Products p ON i.ProductId = p.ProductId
                WHERE p.Category = @CategoryId 
                    AND i.TenantId = @TenantId 
                    AND i.Status > 0
                ORDER BY p.Name";

            return await connection.QueryAsync<Inventory>(sql, new { CategoryId = categoryId, TenantId = tenantId });
        }

        public async Task<bool> UpdateStockLevelAsync(int tenantId, int productId, int newLevel, string modifiedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Get current stock
                var currentStockSql = "SELECT CurrentStock FROM Inventory WHERE ProductId = @ProductId AND TenantId = @TenantId";
                var currentStock = await connection.QuerySingleOrDefaultAsync<int?>(currentStockSql, 
                    new { ProductId = productId, TenantId = tenantId }, transaction) ?? 0;

                // Update inventory
                var updateInventorySql = @"
                    UPDATE Inventory 
                    SET CurrentStock = @NewLevel,
                        AvailableStock = @NewLevel - ReservedStock,
                        ModifiedOn = GETUTCDATE(),
                        ModifiedBy = @ModifiedBy
                    WHERE ProductId = @ProductId AND TenantId = @TenantId";

                await connection.ExecuteAsync(updateInventorySql, new { 
                    NewLevel = newLevel, 
                    ProductId = productId, 
                    TenantId = tenantId,
                    ModifiedBy = modifiedBy 
                }, transaction);

                // Record stock movement
                var stockMovementSql = @"
                    INSERT INTO StockMovements 
                    (ProductId, TenantId, MovementType, Quantity, PreviousStock, NewStock, Reason, MovementDate, CreatedBy, ModifiedBy, Status)
                    VALUES 
                    (@ProductId, @TenantId, 'Adjustment', @Quantity, @PreviousStock, @NewStock, 'Stock Level Update', GETUTCDATE(), @CreatedBy, @ModifiedBy, 1)";

                await connection.ExecuteAsync(stockMovementSql, new {
                    ProductId = productId,
                    TenantId = tenantId,
                    Quantity = newLevel - currentStock,
                    PreviousStock = currentStock,
                    NewStock = newLevel,
                    CreatedBy = modifiedBy,
                    ModifiedBy = modifiedBy
                }, transaction);

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public async Task<bool> AdjustStockAsync(int tenantId, int productId, int adjustment, string reason, string modifiedBy)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Get current stock
                var currentStockSql = "SELECT CurrentStock FROM Inventory WHERE ProductId = @ProductId AND TenantId = @TenantId";
                var currentStock = await connection.QuerySingleOrDefaultAsync<int?>(currentStockSql, 
                    new { ProductId = productId, TenantId = tenantId }, transaction) ?? 0;

                var newStock = currentStock + adjustment;

                // Update inventory
                var updateInventorySql = @"
                    UPDATE Inventory 
                    SET CurrentStock = @NewStock,
                        AvailableStock = @NewStock - ReservedStock,
                        ModifiedOn = GETUTCDATE(),
                        ModifiedBy = @ModifiedBy
                    WHERE ProductId = @ProductId AND TenantId = @TenantId";

                await connection.ExecuteAsync(updateInventorySql, new { 
                    NewStock = newStock, 
                    ProductId = productId, 
                    TenantId = tenantId,
                    ModifiedBy = modifiedBy 
                }, transaction);

                // Record stock movement
                var stockMovementSql = @"
                    INSERT INTO StockMovements 
                    (ProductId, TenantId, MovementType, Quantity, PreviousStock, NewStock, Reason, MovementDate, CreatedBy, ModifiedBy, Status)
                    VALUES 
                    (@ProductId, @TenantId, @MovementType, @Quantity, @PreviousStock, @NewStock, @Reason, GETUTCDATE(), @CreatedBy, @ModifiedBy, 1)";

                await connection.ExecuteAsync(stockMovementSql, new {
                    ProductId = productId,
                    TenantId = tenantId,
                    MovementType = adjustment > 0 ? "StockIn" : "StockOut",
                    Quantity = adjustment,
                    PreviousStock = currentStock,
                    NewStock = newStock,
                    Reason = reason,
                    CreatedBy = modifiedBy,
                    ModifiedBy = modifiedBy
                }, transaction);

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }

        public async Task<IEnumerable<StockMovement>> GetStockMovementsAsync(int tenantId, int productId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT sm.*, p.Name as ProductName, p.SKU as ProductSKU
                FROM StockMovements sm
                INNER JOIN Products p ON sm.ProductId = p.ProductId
                WHERE sm.ProductId = @ProductId 
                    AND sm.TenantId = @TenantId 
                    AND sm.Status > 0
                ORDER BY sm.MovementDate DESC";

            return await connection.QueryAsync<StockMovement>(sql, new { ProductId = productId, TenantId = tenantId });
        }

        public async Task<StockMovement> RecordStockMovementAsync(StockMovement movement)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                INSERT INTO StockMovements 
                (ProductId, TenantId, MovementType, Quantity, PreviousStock, NewStock, UnitCost, TotalCost, Reason, Reference, MovementDate, Status, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                OUTPUT INSERTED.*
                VALUES 
                (@ProductId, @TenantId, @MovementType, @Quantity, @PreviousStock, @NewStock, @UnitCost, @TotalCost, @Reason, @Reference, @MovementDate, @Status, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)";

            return await connection.QuerySingleAsync<StockMovement>(sql, movement);
        }

        public async Task<decimal> GetInventoryValueAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT ISNULL(SUM(i.CurrentStock * p.CostPrice), 0)
                FROM Inventory i
                INNER JOIN Products p ON i.ProductId = p.ProductId
                WHERE i.TenantId = @TenantId 
                    AND i.Status > 0 
                    AND p.Status > 0";

            return await connection.QuerySingleAsync<decimal>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<Product>> GetProductsAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT p.*, i.CurrentStock, i.AvailableStock, i.ReservedStock, i.ReorderLevel
                FROM Products p
                LEFT JOIN Inventory i ON p.ProductId = i.ProductId
                WHERE p.TenantId = @TenantId AND p.Status > 0 AND p.IsActive = 1
                ORDER BY p.Name";

            return await connection.QueryAsync<Product>(sql, new { TenantId = tenantId });
        }

        public async Task<Product?> GetProductBySkuAsync(int tenantId, string sku)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT p.*, i.CurrentStock, i.AvailableStock, i.ReservedStock, i.ReorderLevel
                FROM Products p
                LEFT JOIN Inventory i ON p.ProductId = i.ProductId
                WHERE p.SKU = @SKU AND p.TenantId = @TenantId AND p.Status > 0";

            return await connection.QuerySingleOrDefaultAsync<Product>(sql, new { SKU = sku, TenantId = tenantId });
        }
    }
}