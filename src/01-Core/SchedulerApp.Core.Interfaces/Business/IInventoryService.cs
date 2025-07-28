using WellnessSpa.Core.Entities.Inventory;

namespace WellnessSpa.Core.Interfaces.Business
{
    public interface IInventoryService
    {
        Task<Product> CreateProductAsync(Product product);
        Task<Product?> GetProductByIdAsync(int productId, int tenantId);
        Task<IEnumerable<Product>> GetAllProductsAsync(int tenantId);
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category, int tenantId);
        Task<IEnumerable<Product>> GetLowStockProductsAsync(int tenantId);
        Task<bool> UpdateProductAsync(Product product);
        Task<bool> AdjustStockAsync(int productId, int quantity, string movementType, string reason, string processedBy);
        Task<Inventory?> GetInventoryByProductIdAsync(int productId);
        Task<IEnumerable<StockMovement>> GetStockMovementHistoryAsync(int productId);
        Task<bool> RecordSaleAsync(int productId, int quantity, string reference, string processedBy);
        Task<Supplier> CreateSupplierAsync(Supplier supplier);
        Task<IEnumerable<Supplier>> GetSuppliersAsync(int tenantId);
    }
}