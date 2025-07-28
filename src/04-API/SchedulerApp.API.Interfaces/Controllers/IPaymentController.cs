using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Core.Entities.Payments;

namespace WellnessSpa.API.Interfaces.Controllers
{
    public interface IPaymentController
    {
        Task<ActionResult<IApiResult<Payment>>> CreatePaymentAsync(Payment payment);
        Task<ActionResult<IApiResult<Payment>>> GetPaymentAsync(int id);
        Task<ActionResult<IPaginatedResult<Payment>>> GetPaymentsAsync(int page = 1, int size = 10);
        Task<ActionResult<IApiResult<IEnumerable<Payment>>>> GetPaymentsByClientAsync(int clientId);
        Task<ActionResult<IApiResult<IEnumerable<Payment>>>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<ActionResult<IApiResult<IEnumerable<Payment>>>> GetPendingPaymentsAsync();
        Task<ActionResult<IApiResult<IEnumerable<Payment>>>> GetTodaysPaymentsAsync();
        Task<ActionResult<IApiResult<Payment>>> UpdatePaymentAsync(int id, Payment payment);
        Task<ActionResult<IApiResult>> UpdatePaymentStatusAsync(int id, int status);
        Task<ActionResult<IApiResult<Refund>>> ProcessRefundAsync(int paymentId, decimal amount, string reason);
        Task<ActionResult<IApiResult<decimal>>> GetTotalRevenueAsync(DateTime startDate, DateTime endDate);
        Task<ActionResult<IApiResult<decimal>>> GetOutstandingAmountAsync();
    }
}