using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Core.Entities.Enums;
using WellnessSpa.Core.Interfaces.Data.Base;

namespace WellnessSpa.Core.Interfaces.Data
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetPaymentsByClientAsync(int clientId, int tenantId);
        Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate, int tenantId);
        Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus status, int tenantId);
        Task<IEnumerable<Payment>> GetPaymentsByMethodAsync(PaymentMethod method, int tenantId);
        Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId, int tenantId);
        Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate, int tenantId);
        Task<IEnumerable<Payment>> GetPendingPaymentsAsync(int tenantId);
    }
}