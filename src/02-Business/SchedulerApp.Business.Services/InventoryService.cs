using WellnessSpa.Core.Entities.Enums;
using WellnessSpa.Core.Entities.Inventory;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;

        public InventoryService(IInventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            // Products are managed through the inventory repository
            // This would create a product record in the Products table
            throw new NotImplementedException("Product creation should be handled through inventory management");
        }

        public async Task<Product?> GetProductByIdAsync(int productId, int tenantId)
        {
            return await _inventoryRepository.GetProductBySkuAsync(tenantId, productId.ToString());
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync(int tenantId)
        {
            return await _inventoryRepository.GetProductsAsync(tenantId);
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category, int tenantId)
        {
            return await _inventoryRepository.GetProductsAsync(tenantId); // TODO: Filter by category when repository supports it
        }

        public async Task<IEnumerable<Product>> GetLowStockProductsAsync(int tenantId)
        {
            var lowStockInventory = await _inventoryRepository.GetLowStockItemsAsync(tenantId);
            return await _inventoryRepository.GetProductsAsync(tenantId);
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            // Product updates would be handled through inventory updates
            throw new NotImplementedException("Product updates should be handled through inventory management");
        }

        public async Task<bool> AdjustStockAsync(int productId, int quantity, string reason, int tenantId, string processedBy)
        {
            return await _inventoryRepository.AdjustStockAsync(productId, quantity, tenantId, reason, processedBy);
        }

        public async Task<Inventory?> GetInventoryByProductIdAsync(int productId, int tenantId)
        {
            var inventoryList = await _inventoryRepository.GetByProductIdAsync(tenantId, productId);
            return inventoryList?.FirstOrDefault();
        }

        public async Task<IEnumerable<StockMovement>> GetStockMovementHistoryAsync(int productId)
        {
            return await _inventoryRepository.GetStockMovementsAsync(0, productId); // TODO: Get proper tenant ID
        }

        public async Task<bool> RecordSaleAsync(int productId, int quantity, string reference, string processedBy)
        {
            return await _inventoryRepository.AdjustStockAsync(productId, -quantity, 0, $"Sale: {reference}", processedBy);
        }

        public async Task<Supplier> CreateSupplierAsync(Supplier supplier)
        {
            throw new NotImplementedException("Supplier management not implemented in current repository structure");
        }

        public async Task<IEnumerable<Supplier>> GetSuppliersAsync(int tenantId)
        {
            throw new NotImplementedException("Supplier management not implemented in current repository structure");
        }

        // Additional convenience methods matching the interface signature
        public async Task<bool> AdjustStockAsync(int productId, int quantity, string movementType, string reason, string processedBy)
        {
            return await _inventoryRepository.AdjustStockAsync(productId, quantity, 0, $"{movementType}: {reason}", processedBy);
        }

        public async Task<Inventory?> GetInventoryByProductIdAsync(int productId)
        {
            var inventory = await _inventoryRepository.GetByProductIdAsync(0, productId); // TODO: Get proper tenant ID
            return inventory?.FirstOrDefault();
        }
    }
}