using WellnessSpa.Core.Entities.Enums;
using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Core.Interfaces.Business;
using WellnessSpa.Data.Interfaces;

namespace WellnessSpa.Business.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IBookingRepository bookingRepository)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<Payment> CreatePaymentAsync(Payment payment)
        {
            payment.PaymentDate = DateTime.UtcNow;
            payment.CreatedOn = DateTime.UtcNow;
            payment.ModifiedOn = DateTime.UtcNow;
            payment.Status = 1;

            return await _paymentRepository.CreateAsync(payment);
        }

        public async Task<Payment?> GetPaymentByIdAsync(int paymentId, int tenantId)
        {
            return await _paymentRepository.GetByIdAsync(paymentId, tenantId);
        }

        public async Task<Payment?> GetPaymentAsync(int paymentId, int tenantId)
        {
            return await _paymentRepository.GetByIdAsync(paymentId, tenantId);
        }

        public async Task<(IEnumerable<Payment>, int)> GetPaymentsAsync(int tenantId, int page, int size)
        {
            var payments = await _paymentRepository.GetAllAsync(tenantId);
            var totalCount = payments.Count();
            var paginatedPayments = payments.Skip((page - 1) * size).Take(size);
            return (paginatedPayments, totalCount);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByClientAsync(int tenantId, int clientId)
        {
            return await _paymentRepository.GetByClientIdAsync(tenantId, clientId);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(int tenantId, DateTime startDate, DateTime endDate)
        {
            return await _paymentRepository.GetByDateRangeAsync(tenantId, startDate, endDate);
        }

        public async Task<IEnumerable<Payment>> GetTodaysPaymentsAsync(int tenantId)
        {
            return await _paymentRepository.GetTodaysPaymentsAsync(tenantId);
        }

        public async Task<Refund> ProcessRefundAsync(int paymentId, decimal amount, string reason, int tenantId, string processedBy)
        {
            var refund = new Refund
            {
                TenantId = tenantId,
                OriginalPaymentId = paymentId,
                Amount = amount,
                Reason = reason,
                RefundDate = DateTime.UtcNow,
                ProcessedBy = processedBy,
                RefundStatus = "Completed",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = processedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = processedBy,
                Status = 1
            };

            // For now, just return the refund since we don't have a refund repository
            // In a real implementation, this would be saved to the database
            return refund;
        }

        public async Task<Payment> UpdatePaymentAsync(Payment payment)
        {
            payment.ModifiedOn = DateTime.UtcNow;
            await _paymentRepository.UpdateAsync(payment);
            return payment;
        }

        public async Task UpdatePaymentStatusAsync(int paymentId, int status, int tenantId, string modifiedBy)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId, tenantId);
            if (payment != null)
            {
                payment.ModifiedOn = DateTime.UtcNow;
                payment.ModifiedBy = modifiedBy;
                await _paymentRepository.UpdateAsync(payment);
            }
        }

        public async Task<decimal> GetTotalRevenueAsync(int tenantId, DateTime startDate, DateTime endDate)
        {
            return await _paymentRepository.GetTotalRevenueAsync(tenantId, startDate, endDate);
        }

        public async Task<decimal> GetOutstandingAmountAsync(int tenantId)
        {
            return await _paymentRepository.GetTotalOutstandingAsync(tenantId);
        }

        public async Task<IEnumerable<Payment>> GetPendingPaymentsAsync(int tenantId)
        {
            return await _paymentRepository.GetPendingPaymentsAsync(tenantId);
        }

        public async Task<bool> VerifyPaymentAsync(int paymentId, string verifiedBy, int tenantId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId, tenantId);
            if (payment == null) return false;

            payment.ModifiedOn = DateTime.UtcNow;
            payment.ModifiedBy = verifiedBy;

            return await _paymentRepository.UpdateAsync(payment);
        }

        public async Task<Payment> CreateBankTransferPaymentAsync(Payment payment, string bankReference, string uploadedReceiptPath)
        {
            // Set bank transfer specific properties
            payment.PaymentMethod = PaymentMethod.BankTransfer;
            payment.PaymentStatus = PaymentStatus.Pending; // Bank transfers start as pending
            payment.PaymentReference = bankReference;
            payment.PaymentDate = DateTime.UtcNow;
            payment.CreatedOn = DateTime.UtcNow;
            payment.ModifiedOn = DateTime.UtcNow;
            payment.Status = 1;
            payment.Notes = $"Bank transfer receipt uploaded: {uploadedReceiptPath}";

            var createdPayment = await _paymentRepository.CreateAsync(payment);

            // In a real system, you would also save receipt file information
            // For now, we'll just log the receipt path in the notes
            return createdPayment;
        }

        public async Task<bool> VerifyBankTransferAsync(int paymentId, decimal actualAmount, string verificationNotes, int tenantId, string verifiedBy)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId, tenantId);
            if (payment == null) return false;

            if (payment.PaymentMethod != PaymentMethod.BankTransfer)
                throw new InvalidOperationException("This method can only be used for bank transfer payments");

            // Verify amount matches
            if (payment.Amount != actualAmount)
            {
                // Handle amount mismatch
                payment.PaymentStatus = PaymentStatus.Failed;
                payment.Notes = $"Amount mismatch: Expected {payment.Amount}, Received {actualAmount}. {verificationNotes}";
            }
            else
            {
                payment.PaymentStatus = PaymentStatus.Paid;
                payment.Notes = $"Bank transfer verified successfully. {verificationNotes}";
            }

            payment.ModifiedOn = DateTime.UtcNow;
            payment.ModifiedBy = verifiedBy;

            return await _paymentRepository.UpdateAsync(payment);
        }

        public async Task<Payment> CreatePartialPaymentAsync(int originalPaymentId, decimal partialAmount, PaymentMethod paymentMethod, string createdBy, int tenantId)
        {
            var originalPayment = await _paymentRepository.GetByIdAsync(originalPaymentId, tenantId);
            if (originalPayment == null)
                throw new ArgumentException("Original payment not found");

            // Calculate remaining amount
            var remainingAmount = originalPayment.Amount - partialAmount;
            if (remainingAmount < 0)
                throw new InvalidOperationException("Partial payment amount cannot exceed original amount");

            // Create partial payment record
            var partialPayment = new Payment
            {
                TenantId = tenantId,
                ClientId = originalPayment.ClientId,
                BookingId = originalPayment.BookingId,
                Amount = partialAmount,
                PaymentMethod = paymentMethod,
                PaymentStatus = PaymentStatus.Paid,
                PaymentReference = $"PARTIAL-{originalPayment.PaymentId}-{DateTime.UtcNow:yyyyMMddHHmmss}",
                PaymentDate = DateTime.UtcNow,
                Notes = $"Partial payment for original payment {originalPayment.PaymentId}",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = createdBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = createdBy,
                Status = 1
            };

            var createdPartialPayment = await _paymentRepository.CreateAsync(partialPayment);

            // Update original payment status if fully paid
            if (remainingAmount == 0)
            {
                originalPayment.PaymentStatus = PaymentStatus.Paid;
                originalPayment.Notes = $"Fully paid through partial payments. Last partial payment: {createdPartialPayment.PaymentId}";
                originalPayment.ModifiedOn = DateTime.UtcNow;
                originalPayment.ModifiedBy = createdBy;
                await _paymentRepository.UpdateAsync(originalPayment);
            }

            return createdPartialPayment;
        }

        public async Task<bool> ProcessPaymentReconciliationAsync(int paymentId, string reconciliationNotes, int tenantId, string processedBy)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId, tenantId);
            if (payment == null) return false;

            payment.Notes = $"{payment.Notes} | Reconciliation: {reconciliationNotes}";
            payment.ModifiedOn = DateTime.UtcNow;
            payment.ModifiedBy = processedBy;

            return await _paymentRepository.UpdateAsync(payment);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByMethodAsync(PaymentMethod paymentMethod, int tenantId)
        {
            return await _paymentRepository.GetByPaymentMethodAsync(tenantId, (int)paymentMethod);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus paymentStatus, int tenantId)
        {
            return await _paymentRepository.GetByStatusAsync(tenantId, (int)paymentStatus);
        }

        public async Task<bool> ProcessPaymentChargebackAsync(int paymentId, string chargebackReason, int tenantId, string processedBy)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId, tenantId);
            if (payment == null) return false;

            // Create a refund record for the chargeback
            var chargebackRefund = new Refund
            {
                TenantId = tenantId,
                OriginalPaymentId = paymentId,
                Amount = payment.Amount,
                Reason = $"Chargeback: {chargebackReason}",
                RefundDate = DateTime.UtcNow,
                ProcessedBy = processedBy,
                RefundStatus = "Completed",
                CreatedOn = DateTime.UtcNow,
                CreatedBy = processedBy,
                ModifiedOn = DateTime.UtcNow,
                ModifiedBy = processedBy,
                Status = 1
            };

            // Update payment status to failed due to chargeback
            payment.PaymentStatus = PaymentStatus.Failed;
            payment.Notes = $"{payment.Notes} | Chargeback processed: {chargebackReason}";
            payment.ModifiedOn = DateTime.UtcNow;
            payment.ModifiedBy = processedBy;

            await _paymentRepository.UpdateAsync(payment);

            // In a real system, you would save the refund record to a refund repository
            return true;
        }

        public async Task<decimal> GetPaymentSummaryAsync(int tenantId, DateTime startDate, DateTime endDate)
        {
            var payments = await _paymentRepository.GetByDateRangeAsync(tenantId, startDate, endDate);
            return payments.Where(p => p.PaymentStatus == PaymentStatus.Paid).Sum(p => p.Amount);
        }
    }
}