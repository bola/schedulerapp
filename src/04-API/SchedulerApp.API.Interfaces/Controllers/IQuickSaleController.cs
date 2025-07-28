using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Sales;

namespace WellnessSpa.API.Interfaces.Controllers
{
    public interface IQuickSaleController
    {
        Task<ActionResult<IApiResult<QuickSale>>> CreateSaleAsync(QuickSale sale);
        Task<ActionResult<IApiResult<QuickSale>>> GetSaleAsync(int id);
        Task<ActionResult<IPaginatedResult<QuickSale>>> GetSalesAsync(int page = 1, int size = 10);
        Task<ActionResult<IApiResult<IEnumerable<QuickSale>>>> GetTodaysSalesAsync();
        Task<ActionResult<IApiResult<IEnumerable<QuickSale>>>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<ActionResult<IApiResult<IEnumerable<QuickSale>>>> GetSalesByClientAsync(int clientId);
        Task<ActionResult<IApiResult<QuickSale>>> UpdateSaleAsync(int id, QuickSale sale);
        Task<ActionResult<IApiResult>> DeleteSaleAsync(int id);
        Task<ActionResult<IApiResult<IEnumerable<QuickSaleItem>>>> GetSaleItemsAsync(int saleId);
        Task<ActionResult<IApiResult<QuickSaleItem>>> AddSaleItemAsync(int saleId, QuickSaleItem item);
        Task<ActionResult<IApiResult<QuickSaleItem>>> UpdateSaleItemAsync(int saleId, int itemId, QuickSaleItem item);
        Task<ActionResult<IApiResult<decimal>>> GetTotalSalesAsync(DateTime startDate, DateTime endDate);
    }
}