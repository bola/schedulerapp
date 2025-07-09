using Dapper;
using WellnessSpa.Core.Entities.Sales;
using WellnessSpa.Data.Interfaces;
using WellnessSpa.Data.Repositories.Base;
using WellnessSpa.Data.Repositories.Infrastructure;

namespace WellnessSpa.Data.Repositories
{
    public class QuickSaleRepository : BaseRepository<QuickSale>, IQuickSaleRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public QuickSaleRepository(IDbConnectionFactory connectionFactory)
            : base(connectionFactory.GetConnectionString(), "QuickSales")
        {
            _connectionFactory = connectionFactory;
        }

        protected override string GetIdPropertyName() => "SaleId";

        public async Task<IEnumerable<QuickSale>> GetAllAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT qs.*, 
                       c.FirstName + ' ' + c.LastName as ClientName
                FROM QuickSales qs
                LEFT JOIN Clients c ON qs.ClientId = c.ClientId
                WHERE qs.TenantId = @TenantId 
                    AND qs.Status > 0
                ORDER BY qs.SaleDate DESC";

            return await connection.QueryAsync<QuickSale>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<QuickSale>> GetByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT qs.*, 
                       c.FirstName + ' ' + c.LastName as ClientName
                FROM QuickSales qs
                LEFT JOIN Clients c ON qs.ClientId = c.ClientId
                WHERE qs.SaleDate BETWEEN @StartDate AND @EndDate
                    AND qs.TenantId = @TenantId 
                    AND qs.Status > 0
                ORDER BY qs.SaleDate DESC";

            return await connection.QueryAsync<QuickSale>(sql, new { 
                TenantId = tenantId,
                StartDate = startDate, 
                EndDate = endDate 
            });
        }

        public async Task<IEnumerable<QuickSale>> GetByClientIdAsync(int tenantId, int clientId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT qs.*, 
                       c.FirstName + ' ' + c.LastName as ClientName
                FROM QuickSales qs
                INNER JOIN Clients c ON qs.ClientId = c.ClientId
                WHERE qs.ClientId = @ClientId 
                    AND qs.TenantId = @TenantId 
                    AND qs.Status > 0
                ORDER BY qs.SaleDate DESC";

            return await connection.QueryAsync<QuickSale>(sql, new { TenantId = tenantId, ClientId = clientId });
        }

        public async Task<IEnumerable<QuickSale>> GetTodaysSalesAsync(int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT qs.*, 
                       c.FirstName + ' ' + c.LastName as ClientName
                FROM QuickSales qs
                LEFT JOIN Clients c ON qs.ClientId = c.ClientId
                WHERE CAST(qs.SaleDate AS DATE) = CAST(GETUTCDATE() AS DATE)
                    AND qs.TenantId = @TenantId 
                    AND qs.Status > 0
                ORDER BY qs.SaleDate DESC";

            return await connection.QueryAsync<QuickSale>(sql, new { TenantId = tenantId });
        }

        public async Task<IEnumerable<QuickSaleItem>> GetSaleItemsAsync(int tenantId, int saleId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT qsi.*
                FROM QuickSaleItems qsi
                WHERE qsi.SaleId = @SaleId 
                    AND qsi.Status > 0
                ORDER BY qsi.CreatedOn";

            return await connection.QueryAsync<QuickSaleItem>(sql, new { SaleId = saleId });
        }

        public async Task<decimal> GetTotalSalesAsync(int tenantId, DateTime startDate, DateTime endDate)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT ISNULL(SUM(TotalAmount), 0) 
                FROM QuickSales 
                WHERE TenantId = @TenantId 
                    AND Status > 0 
                    AND SaleDate BETWEEN @StartDate AND @EndDate";

            return await connection.QuerySingleAsync<decimal>(sql, new { 
                TenantId = tenantId, 
                StartDate = startDate, 
                EndDate = endDate 
            });
        }

        public async Task<IEnumerable<QuickSale>> GetSalesByProductAsync(int tenantId, int productId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT DISTINCT qs.*, 
                       c.FirstName + ' ' + c.LastName as ClientName
                FROM QuickSales qs
                INNER JOIN QuickSaleItems qsi ON qs.SaleId = qsi.SaleId
                LEFT JOIN Clients c ON qs.ClientId = c.ClientId
                WHERE qsi.ItemId = @ProductId 
                    AND qsi.ItemType = 'product'
                    AND qs.TenantId = @TenantId 
                    AND qs.Status > 0
                    AND qsi.Status > 0
                ORDER BY qs.SaleDate DESC";

            return await connection.QueryAsync<QuickSale>(sql, new { TenantId = tenantId, ProductId = productId });
        }

        public async Task<IEnumerable<QuickSale>> GetSalesByServiceAsync(int tenantId, int serviceId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT DISTINCT qs.*, 
                       c.FirstName + ' ' + c.LastName as ClientName
                FROM QuickSales qs
                INNER JOIN QuickSaleItems qsi ON qs.SaleId = qsi.SaleId
                LEFT JOIN Clients c ON qs.ClientId = c.ClientId
                WHERE qsi.ItemId = @ServiceId 
                    AND qsi.ItemType = 'service'
                    AND qs.TenantId = @TenantId 
                    AND qs.Status > 0
                    AND qsi.Status > 0
                ORDER BY qs.SaleDate DESC";

            return await connection.QueryAsync<QuickSale>(sql, new { TenantId = tenantId, ServiceId = serviceId });
        }

        public async Task<QuickSaleItem> AddSaleItemAsync(QuickSaleItem item)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                INSERT INTO QuickSaleItems 
                (SaleId, ItemType, ItemId, ItemName, Quantity, UnitPrice, Discount, TotalPrice, Notes,
                 Status, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                OUTPUT INSERTED.SaleItemId
                VALUES 
                (@SaleId, @ItemType, @ItemId, @ItemName, @Quantity, @UnitPrice, @Discount, @TotalPrice, @Notes,
                 @Status, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)";

            var saleItemId = await connection.QuerySingleAsync<int>(sql, item);
            item.SaleItemId = saleItemId;
            
            return item;
        }

        public async Task<bool> UpdateSaleItemAsync(QuickSaleItem item)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                UPDATE QuickSaleItems 
                SET ItemType = @ItemType,
                    ItemId = @ItemId,
                    ItemName = @ItemName,
                    Quantity = @Quantity,
                    UnitPrice = @UnitPrice,
                    Discount = @Discount,
                    TotalPrice = @TotalPrice,
                    Notes = @Notes,
                    ModifiedOn = @ModifiedOn,
                    ModifiedBy = @ModifiedBy
                WHERE SaleItemId = @SaleItemId";

            var affectedRows = await connection.ExecuteAsync(sql, item);
            return affectedRows > 0;
        }

        // Legacy methods for backward compatibility
        public async Task<IEnumerable<QuickSale>> GetByStaffAsync(int staffId, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT qs.*, 
                       c.FirstName + ' ' + c.LastName as ClientName
                FROM QuickSales qs
                LEFT JOIN Clients c ON qs.ClientId = c.ClientId
                WHERE qs.SoldBy = @StaffId 
                    AND qs.TenantId = @TenantId 
                    AND qs.Status > 0
                ORDER BY qs.SaleDate DESC";

            return await connection.QueryAsync<QuickSale>(sql, new { StaffId = staffId.ToString(), TenantId = tenantId });
        }

        public async Task<IEnumerable<QuickSale>> GetByClientAsync(int clientId, int tenantId)
        {
            return await GetByClientIdAsync(tenantId, clientId);
        }

        public async Task<QuickSale?> GetByReceiptAsync(string receipt, int tenantId)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT qs.*, 
                       c.FirstName + ' ' + c.LastName as ClientName
                FROM QuickSales qs
                LEFT JOIN Clients c ON qs.ClientId = c.ClientId
                WHERE qs.ReceiptNumber = @Receipt 
                    AND qs.TenantId = @TenantId 
                    AND qs.Status > 0";

            return await connection.QuerySingleOrDefaultAsync<QuickSale>(sql, new { Receipt = receipt, TenantId = tenantId });
        }

        public async Task<QuickSale> CreateSaleWithItemsAsync(QuickSale sale, IEnumerable<QuickSaleItem> items)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Create the sale
                var saleId = await connection.QuerySingleAsync<int>(@"
                    INSERT INTO QuickSales 
                    (TenantId, ClientId, TotalAmount, TaxAmount, NetAmount, PaymentMethod, PaymentStatus, 
                     SaleDate, SoldBy, Notes, ReceiptNumber, TransactionId,
                     Status, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                    OUTPUT INSERTED.SaleId
                    VALUES 
                    (@TenantId, @ClientId, @TotalAmount, @TaxAmount, @NetAmount, @PaymentMethod, @PaymentStatus,
                     @SaleDate, @SoldBy, @Notes, @ReceiptNumber, @TransactionId,
                     @Status, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)", sale, transaction);

                // Create the sale items
                foreach (var item in items)
                {
                    item.SaleId = saleId;
                    await connection.ExecuteAsync(@"
                        INSERT INTO QuickSaleItems 
                        (SaleId, ItemType, ItemId, ItemName, Quantity, UnitPrice, Discount, TotalPrice, Notes,
                         Status, CreatedOn, CreatedBy, ModifiedOn, ModifiedBy)
                        VALUES 
                        (@SaleId, @ItemType, @ItemId, @ItemName, @Quantity, @UnitPrice, @Discount, @TotalPrice, @Notes,
                         @Status, @CreatedOn, @CreatedBy, @ModifiedOn, @ModifiedBy)", item, transaction);
                }

                transaction.Commit();

                // Return the created sale with ID
                sale.SaleId = saleId;
                return sale;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<decimal> GetTotalSalesAmountAsync(int tenantId, DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT ISNULL(SUM(TotalAmount), 0) 
                FROM QuickSales 
                WHERE TenantId = @TenantId 
                    AND Status > 0";

            if (startDate.HasValue && endDate.HasValue)
            {
                sql += " AND SaleDate BETWEEN @StartDate AND @EndDate";
                return await connection.QuerySingleAsync<decimal>(sql, new { 
                    TenantId = tenantId, 
                    StartDate = startDate, 
                    EndDate = endDate 
                });
            }

            return await connection.QuerySingleAsync<decimal>(sql, new { TenantId = tenantId });
        }

        public async Task<int> GetTotalSalesCountAsync(int tenantId, DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            
            var sql = @"
                SELECT COUNT(*) 
                FROM QuickSales 
                WHERE TenantId = @TenantId 
                    AND Status > 0";

            if (startDate.HasValue && endDate.HasValue)
            {
                sql += " AND SaleDate BETWEEN @StartDate AND @EndDate";
                return await connection.QuerySingleAsync<int>(sql, new { 
                    TenantId = tenantId, 
                    StartDate = startDate, 
                    EndDate = endDate 
                });
            }

            return await connection.QuerySingleAsync<int>(sql, new { TenantId = tenantId });
        }
    }
}