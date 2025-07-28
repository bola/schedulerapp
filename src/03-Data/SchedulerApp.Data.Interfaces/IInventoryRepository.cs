using WellnessSpa.Core.Entities.Inventory;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IInventoryRepository : IRepository<Inventory>
    {
        Task<IEnumerable<Inventory>> GetLowStockItemsAsync(int tenantId);
        Task<IEnumerable<Inventory>> GetByProductIdAsync(int tenantId, int productId);
        Task<IEnumerable<Inventory>> GetByCategoryAsync(int tenantId, int categoryId);
        Task<bool> UpdateStockLevelAsync(int tenantId, int productId, int newLevel, string modifiedBy);
        Task<bool> AdjustStockAsync(int tenantId, int productId, int adjustment, string reason, string modifiedBy);
        Task<IEnumerable<StockMovement>> GetStockMovementsAsync(int tenantId, int productId);
        Task<StockMovement> RecordStockMovementAsync(StockMovement movement);
        Task<decimal> GetInventoryValueAsync(int tenantId);
        Task<IEnumerable<Product>> GetProductsAsync(int tenantId);
        Task<Product?> GetProductBySkuAsync(int tenantId, string sku);
    }
}