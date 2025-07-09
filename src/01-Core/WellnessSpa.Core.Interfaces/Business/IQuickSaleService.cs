using WellnessSpa.Core.Entities.Sales;

namespace WellnessSpa.Core.Interfaces.Business
{
    public interface IQuickSaleService
    {
        Task<QuickSale> CreateQuickSaleAsync(QuickSale quickSale, IEnumerable<QuickSaleItem> items);
        Task<QuickSale?> GetQuickSaleByIdAsync(int saleId, int tenantId);
        Task<IEnumerable<QuickSale>> GetQuickSalesByDateAsync(DateTime date, int tenantId);
        Task<IEnumerable<QuickSale>> GetQuickSalesByDateRangeAsync(DateTime startDate, DateTime endDate, int tenantId);
        Task<decimal> GetDailySalesTotal(DateTime date, int tenantId);
        Task<IEnumerable<QuickSale>> GetSalesByStaffAsync(string staffName, DateTime date, int tenantId);
        Task<string> GenerateReceiptNumberAsync(int tenantId);
        Task<bool> VoidSaleAsync(int saleId, string reason, int tenantId, string voidedBy);
    }
}