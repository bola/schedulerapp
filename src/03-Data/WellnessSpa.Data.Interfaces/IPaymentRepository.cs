using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Data.Interfaces.Base;

namespace WellnessSpa.Data.Interfaces
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetByClientIdAsync(int tenantId, int clientId);
        Task<IEnumerable<Payment>> GetByBookingIdAsync(int tenantId, int bookingId);
        Task<IEnumerable<Payment>> GetByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<Payment>> GetByStatusAsync(int tenantId, int status);
        Task<IEnumerable<Payment>> GetByPaymentMethodAsync(int tenantId, int paymentMethod);
        Task<Payment?> GetByReferenceAsync(int tenantId, string reference);
        Task<decimal> GetTotalRevenueAsync(int tenantId, DateTime startDate, DateTime endDate);
        Task<decimal> GetTotalOutstandingAsync(int tenantId);
        Task<IEnumerable<Payment>> GetPendingPaymentsAsync(int tenantId);
        Task<IEnumerable<Payment>> GetTodaysPaymentsAsync(int tenantId);
    }
}