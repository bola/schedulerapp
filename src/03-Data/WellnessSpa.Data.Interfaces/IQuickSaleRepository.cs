using WellnessSpa.Core.Entities.Sales;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IQuickSaleRepository : IRepository<QuickSale>
    {
        Task<IEnumerable<QuickSale>> GetByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<QuickSale>> GetByClientIdAsync(int tenantId, int clientId);
        Task<IEnumerable<QuickSale>> GetTodaysSalesAsync(int tenantId);
        Task<IEnumerable<QuickSaleItem>> GetSaleItemsAsync(int tenantId, int saleId);
        Task<decimal> GetTotalSalesAsync(int tenantId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<QuickSale>> GetSalesByProductAsync(int tenantId, int productId);
        Task<IEnumerable<QuickSale>> GetSalesByServiceAsync(int tenantId, int serviceId);
        Task<QuickSaleItem> AddSaleItemAsync(QuickSaleItem item);
        Task<bool> UpdateSaleItemAsync(QuickSaleItem item);
    }
}