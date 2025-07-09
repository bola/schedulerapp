using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Core.Entities.Enums;

namespace WellnessSpa.Core.Interfaces.Business
{
    public interface IPaymentService
    {
        Task<Payment> CreatePaymentAsync(Payment payment);
        Task<Payment?> GetPaymentByIdAsync(int paymentId, int tenantId);
        Task<Payment?> GetPaymentAsync(int paymentId, int tenantId);
        Task<(IEnumerable<Payment>, int)> GetPaymentsAsync(int tenantId, int page, int size);
        Task<IEnumerable<Payment>> GetPaymentsByClientAsync(int tenantId, int clientId);
        Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<Payment>> GetPendingPaymentsAsync(int tenantId);
        Task<IEnumerable<Payment>> GetTodaysPaymentsAsync(int tenantId);
        Task<Payment> UpdatePaymentAsync(Payment payment);
        Task UpdatePaymentStatusAsync(int paymentId, int status, int tenantId, string modifiedBy);
        Task<Refund> ProcessRefundAsync(int paymentId, decimal amount, string reason, int tenantId, string processedBy);
        Task<decimal> GetTotalRevenueAsync(int tenantId, DateTime startDate, DateTime endDate);
        Task<decimal> GetOutstandingAmountAsync(int tenantId);
        Task<bool> VerifyPaymentAsync(int paymentId, string verifiedBy, int tenantId);
        Task<Payment> CreateBankTransferPaymentAsync(Payment payment, string bankReference, string receiptPath);
        Task<bool> VerifyBankTransferAsync(int paymentId, decimal actualAmount, string verificationNotes, int tenantId, string verifiedBy);
        Task<Payment> CreatePartialPaymentAsync(int originalPaymentId, decimal partialAmount, PaymentMethod paymentMethod, string createdBy, int tenantId);
    }
}