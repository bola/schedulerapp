using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Inventory;

namespace WellnessSpa.API.Interfaces.Controllers
{
    public interface IInventoryController
    {
        Task<ActionResult<IApiResult<Product>>> CreateProductAsync(Product product);
        Task<ActionResult<IApiResult<Product>>> GetProductAsync(int id);
        Task<ActionResult<IPaginatedResult<Product>>> GetProductsAsync(int page = 1, int size = 10);
        Task<ActionResult<IApiResult<Product>>> UpdateProductAsync(int id, Product product);
        Task<ActionResult<IApiResult>> DeleteProductAsync(int id);
        Task<ActionResult<IApiResult<Inventory>>> GetInventoryAsync(int productId);
        Task<ActionResult<IApiResult<IEnumerable<Inventory>>>> GetLowStockItemsAsync();
        Task<ActionResult<IApiResult>> UpdateStockLevelAsync(int productId, int newLevel);
        Task<ActionResult<IApiResult>> AdjustStockAsync(int productId, int adjustment, string reason);
        Task<ActionResult<IApiResult<IEnumerable<StockMovement>>>> GetStockMovementsAsync(int productId);
        Task<ActionResult<IApiResult<decimal>>> GetInventoryValueAsync();
        Task<ActionResult<IApiResult<IEnumerable<Supplier>>>> GetSuppliersAsync();
        Task<ActionResult<IApiResult<Supplier>>> CreateSupplierAsync(Supplier supplier);
    }
}