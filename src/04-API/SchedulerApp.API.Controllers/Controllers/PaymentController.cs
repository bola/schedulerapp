using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Controllers.Base;
using WellnessSpa.API.Controllers.Common;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.API.Interfaces.Controllers;
using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Core.Interfaces.Business;

namespace WellnessSpa.API.Controllers.Controllers
{
    [Route("api/v{version:apiVersion}/payments")]
    public class PaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<ActionResult<IApiResult<Payment>>> CreatePaymentAsync(Payment payment)
        {
            try
            {
                payment.TenantId = TenantId;
                payment.CreatedBy = UserId;
                var result = await _paymentService.CreatePaymentAsync(payment);
                return Success(result, "Payment created successfully");
            }
            catch (Exception ex)
            {
                return Error<Payment>(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IApiResult<Payment>>> GetPaymentAsync(int id)
        {
            try
            {
                var result = await _paymentService.GetPaymentAsync(id, TenantId);
                if (result == null)
                    return NotFound<Payment>("Payment not found");
                
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<Payment>(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IPaginatedResult<Payment>>> GetPaymentsAsync(int page = 1, int size = 10)
        {
            try
            {
                var (payments, totalCount) = await _paymentService.GetPaymentsAsync(TenantId, page, size);
                return Paginated(payments, page, size, totalCount);
            }
            catch (Exception ex)
            {
                return BadRequest(PaginatedResult<Payment>.ErrorResult(ex.Message));
            }
        }

        [HttpGet("client/{clientId}")]
        public async Task<ActionResult<IApiResult<IEnumerable<Payment>>>> GetPaymentsByClientAsync(int clientId)
        {
            try
            {
                var result = await _paymentService.GetPaymentsByClientAsync(TenantId, clientId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Payment>>(ex.Message);
            }
        }

        [HttpGet("date-range")]
        public async Task<ActionResult<IApiResult<IEnumerable<Payment>>>> GetPaymentsByDateRangeAsync(
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate)
        {
            try
            {
                var result = await _paymentService.GetPaymentsByDateRangeAsync(TenantId, startDate, endDate);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Payment>>(ex.Message);
            }
        }

        [HttpGet("pending")]
        public async Task<ActionResult<IApiResult<IEnumerable<Payment>>>> GetPendingPaymentsAsync()
        {
            try
            {
                var result = await _paymentService.GetPendingPaymentsAsync(TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Payment>>(ex.Message);
            }
        }

        [HttpGet("today")]
        public async Task<ActionResult<IApiResult<IEnumerable<Payment>>>> GetTodaysPaymentsAsync()
        {
            try
            {
                var result = await _paymentService.GetTodaysPaymentsAsync(TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<Payment>>(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IApiResult<Payment>>> UpdatePaymentAsync(int id, Payment payment)
        {
            try
            {
                payment.PaymentId = id;
                payment.TenantId = TenantId;
                payment.ModifiedBy = UserId;
                var result = await _paymentService.UpdatePaymentAsync(payment);
                return Success(result, "Payment updated successfully");
            }
            catch (Exception ex)
            {
                return Error<Payment>(ex.Message);
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult<IApiResult>> UpdatePaymentStatusAsync(int id, [FromBody] int status)
        {
            try
            {
                await _paymentService.UpdatePaymentStatusAsync(id, status, TenantId, UserId);
                return Success("Payment status updated successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpPost("{paymentId}/refund")]
        public async Task<ActionResult<IApiResult<Refund>>> ProcessRefundAsync(
            int paymentId, 
            [FromBody] RefundRequest request)
        {
            try
            {
                var result = await _paymentService.ProcessRefundAsync(paymentId, request.Amount, request.Reason, TenantId, UserId);
                return Success(result, "Refund processed successfully");
            }
            catch (Exception ex)
            {
                return Error<Refund>(ex.Message);
            }
        }

        // Interface implementation method
        public async Task<ActionResult<IApiResult<Refund>>> ProcessRefundAsync(int paymentId, decimal amount, string reason)
        {
            try
            {
                var result = await _paymentService.ProcessRefundAsync(paymentId, amount, reason, TenantId, UserId);
                return Success(result, "Refund processed successfully");
            }
            catch (Exception ex)
            {
                return Error<Refund>(ex.Message);
            }
        }

        [HttpGet("revenue")]
        public async Task<ActionResult<IApiResult<decimal>>> GetTotalRevenueAsync(
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate)
        {
            try
            {
                var result = await _paymentService.GetTotalRevenueAsync(TenantId, startDate, endDate);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<decimal>(ex.Message);
            }
        }

        [HttpGet("outstanding")]
        public async Task<ActionResult<IApiResult<decimal>>> GetOutstandingAmountAsync()
        {
            try
            {
                var result = await _paymentService.GetOutstandingAmountAsync(TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<decimal>(ex.Message);
            }
        }

        [HttpPost("bank-transfer")]
        public async Task<ActionResult<IApiResult<Payment>>> CreateBankTransferPaymentAsync([FromBody] BankTransferRequest request)
        {
            try
            {
                var payment = new Payment
                {
                    TenantId = TenantId,
                    ClientId = request.ClientId,
                    BookingId = request.BookingId,
                    Amount = request.Amount,
                    CreatedBy = UserId,
                    ModifiedBy = UserId
                };

                var result = await _paymentService.CreateBankTransferPaymentAsync(payment, request.BankReference, request.ReceiptPath);
                return Success(result, "Bank transfer payment created successfully");
            }
            catch (Exception ex)
            {
                return Error<Payment>(ex.Message);
            }
        }

        [HttpPost("{paymentId}/verify-bank-transfer")]
        public async Task<ActionResult<IApiResult>> VerifyBankTransferAsync(int paymentId, [FromBody] BankTransferVerificationRequest request)
        {
            try
            {
                var result = await _paymentService.VerifyBankTransferAsync(paymentId, request.ActualAmount, request.VerificationNotes, TenantId, UserId);
                return Success($"Bank transfer verification: {(result ? "Success" : "Failed")}");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpPost("partial")]
        public async Task<ActionResult<IApiResult<Payment>>> CreatePartialPaymentAsync([FromBody] PartialPaymentRequest request)
        {
            try
            {
                var result = await _paymentService.CreatePartialPaymentAsync(request.OriginalPaymentId, request.PartialAmount, request.PaymentMethod, UserId, TenantId);
                return Success(result, "Partial payment created successfully");
            }
            catch (Exception ex)
            {
                return Error<Payment>(ex.Message);
            }
        }
    }

    public class RefundRequest
    {
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class BankTransferRequest
    {
        public int ClientId { get; set; }
        public int? BookingId { get; set; }
        public decimal Amount { get; set; }
        public string BankReference { get; set; } = string.Empty;
        public string ReceiptPath { get; set; } = string.Empty;
    }

    public class BankTransferVerificationRequest
    {
        public decimal ActualAmount { get; set; }
        public string VerificationNotes { get; set; } = string.Empty;
    }

    public class PartialPaymentRequest
    {
        public int OriginalPaymentId { get; set; }
        public decimal PartialAmount { get; set; }
        public WellnessSpa.Core.Entities.Enums.PaymentMethod PaymentMethod { get; set; }
    }
}