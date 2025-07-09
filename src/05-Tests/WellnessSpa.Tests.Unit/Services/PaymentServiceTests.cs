using AutoFixture;
using AutoFixture.Xunit2;
using FluentAssertions;
using Moq;
using WellnessSpa.Business.Services;
using WellnessSpa.Core.Entities.Payments;
using WellnessSpa.Core.Enums;
using WellnessSpa.Data.Interfaces;
using Xunit;

namespace WellnessSpa.Tests.Unit.Services
{
    public class PaymentServiceTests
    {
        private readonly Mock<IPaymentRepository> _mockPaymentRepository;
        private readonly PaymentService _paymentService;
        private readonly IFixture _fixture;

        public PaymentServiceTests()
        {
            _mockPaymentRepository = new Mock<IPaymentRepository>();
            _paymentService = new PaymentService(_mockPaymentRepository.Object);

            _fixture = new Fixture();
            _fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(b => _fixture.Behaviors.Remove(b));
            _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        }

        [Theory]
        [AutoData]
        public async Task CreatePaymentAsync_ValidPayment_ReturnsPayment(Payment payment)
        {
            // Arrange
            payment.PaymentId = 0; // New payment
            var createdPayment = _fixture.Build<Payment>()
                .FromSeed(payment)
                .With(p => p.PaymentId, 1)
                .Create();

            _mockPaymentRepository.Setup(x => x.CreateAsync(It.IsAny<Payment>()))
                .ReturnsAsync(createdPayment);

            // Act
            var result = await _paymentService.CreatePaymentAsync(payment);

            // Assert
            result.Should().NotBeNull();
            result.PaymentId.Should().Be(createdPayment.PaymentId);
            result.Amount.Should().Be(payment.Amount);
            result.PaymentMethod.Should().Be(payment.PaymentMethod);
        }

        [Theory]
        [AutoData]
        public async Task GetPaymentAsync_ValidId_ReturnsPayment(Payment payment)
        {
            // Arrange
            var tenantId = 1;
            payment.TenantId = tenantId;

            _mockPaymentRepository.Setup(x => x.GetByIdAsync(payment.PaymentId, tenantId))
                .ReturnsAsync(payment);

            // Act
            var result = await _paymentService.GetPaymentAsync(payment.PaymentId, tenantId);

            // Assert
            result.Should().NotBeNull();
            result!.PaymentId.Should().Be(payment.PaymentId);
            result.Amount.Should().Be(payment.Amount);
        }

        [Theory]
        [AutoData]
        public async Task GetPaymentAsync_InvalidId_ReturnsNull(int paymentId)
        {
            // Arrange
            var tenantId = 1;

            _mockPaymentRepository.Setup(x => x.GetByIdAsync(paymentId, tenantId))
                .ReturnsAsync((Payment?)null);

            // Act
            var result = await _paymentService.GetPaymentAsync(paymentId, tenantId);

            // Assert
            result.Should().BeNull();
        }

        [Theory]
        [AutoData]
        public async Task GetPaymentsByClientAsync_ValidClientId_ReturnsPayments(List<Payment> payments, int clientId)
        {
            // Arrange
            var tenantId = 1;
            payments.ForEach(p => { p.TenantId = tenantId; p.ClientId = clientId; });

            _mockPaymentRepository.Setup(x => x.GetByClientIdAsync(tenantId, clientId))
                .ReturnsAsync(payments);

            // Act
            var result = await _paymentService.GetPaymentsByClientAsync(tenantId, clientId);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(payments.Count);
            result.All(p => p.ClientId == clientId).Should().BeTrue();
        }

        [Theory]
        [AutoData]
        public async Task GetTotalRevenueAsync_ValidDateRange_ReturnsRevenue(decimal expectedRevenue)
        {
            // Arrange
            var tenantId = 1;
            var startDate = DateTime.Today.AddDays(-30);
            var endDate = DateTime.Today;

            _mockPaymentRepository.Setup(x => x.GetTotalRevenueAsync(tenantId, startDate, endDate))
                .ReturnsAsync(expectedRevenue);

            // Act
            var result = await _paymentService.GetTotalRevenueAsync(tenantId, startDate, endDate);

            // Assert
            result.Should().Be(expectedRevenue);
        }

        [Theory]
        [AutoData]
        public async Task GetOutstandingAmountAsync_HasOutstandingPayments_ReturnsAmount(decimal expectedAmount)
        {
            // Arrange
            var tenantId = 1;

            _mockPaymentRepository.Setup(x => x.GetTotalOutstandingAsync(tenantId))
                .ReturnsAsync(expectedAmount);

            // Act
            var result = await _paymentService.GetOutstandingAmountAsync(tenantId);

            // Assert
            result.Should().Be(expectedAmount);
        }

        [Theory]
        [AutoData]
        public async Task UpdatePaymentStatusAsync_ValidPayment_UpdatesStatus(Payment payment, PaymentStatus newStatus)
        {
            // Arrange
            var tenantId = 1;
            var userId = "test-user";
            payment.TenantId = tenantId;

            _mockPaymentRepository.Setup(x => x.GetByIdAsync(payment.PaymentId, tenantId))
                .ReturnsAsync(payment);
            _mockPaymentRepository.Setup(x => x.UpdateAsync(It.IsAny<Payment>()))
                .ReturnsAsync(true);

            // Act
            await _paymentService.UpdatePaymentStatusAsync(payment.PaymentId, (int)newStatus, tenantId, userId);

            // Assert
            _mockPaymentRepository.Verify(x => x.UpdateAsync(It.Is<Payment>(p => 
                p.PaymentId == payment.PaymentId && 
                p.Status == (int)newStatus &&
                p.ModifiedBy == userId)), Times.Once);
        }

        [Theory]
        [AutoData]
        public async Task UpdatePaymentStatusAsync_PaymentNotFound_ThrowsException(int paymentId, PaymentStatus status)
        {
            // Arrange
            var tenantId = 1;
            var userId = "test-user";

            _mockPaymentRepository.Setup(x => x.GetByIdAsync(paymentId, tenantId))
                .ReturnsAsync((Payment?)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => 
                _paymentService.UpdatePaymentStatusAsync(paymentId, (int)status, tenantId, userId));
        }

        [Theory]
        [AutoData]
        public async Task GetPendingPaymentsAsync_HasPendingPayments_ReturnsPayments(List<Payment> pendingPayments)
        {
            // Arrange
            var tenantId = 1;
            pendingPayments.ForEach(p => 
            { 
                p.TenantId = tenantId; 
                p.Status = (int)PaymentStatus.Pending; 
            });

            _mockPaymentRepository.Setup(x => x.GetPendingPaymentsAsync(tenantId))
                .ReturnsAsync(pendingPayments);

            // Act
            var result = await _paymentService.GetPendingPaymentsAsync(tenantId);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(pendingPayments.Count);
            result.All(p => p.Status == (int)PaymentStatus.Pending).Should().BeTrue();
        }

        [Theory]
        [AutoData]
        public async Task ProcessRefundAsync_ValidPayment_ReturnsRefund(Payment payment, decimal refundAmount, string reason)
        {
            // Arrange
            var tenantId = 1;
            var userId = "test-user";
            payment.TenantId = tenantId;
            payment.Status = (int)PaymentStatus.Paid;

            var refund = _fixture.Build<Refund>()
                .With(r => r.PaymentId, payment.PaymentId)
                .With(r => r.Amount, refundAmount)
                .With(r => r.Reason, reason)
                .Create();

            _mockPaymentRepository.Setup(x => x.GetByIdAsync(payment.PaymentId, tenantId))
                .ReturnsAsync(payment);

            // Act
            var result = await _paymentService.ProcessRefundAsync(payment.PaymentId, refundAmount, reason, tenantId, userId);

            // Assert
            result.Should().NotBeNull();
            result.Amount.Should().Be(refundAmount);
            result.Reason.Should().Be(reason);
        }

        [Theory]
        [AutoData]
        public async Task ProcessRefundAsync_PaymentNotPaid_ThrowsException(Payment payment, decimal refundAmount, string reason)
        {
            // Arrange
            var tenantId = 1;
            var userId = "test-user";
            payment.TenantId = tenantId;
            payment.Status = (int)PaymentStatus.Pending;

            _mockPaymentRepository.Setup(x => x.GetByIdAsync(payment.PaymentId, tenantId))
                .ReturnsAsync(payment);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _paymentService.ProcessRefundAsync(payment.PaymentId, refundAmount, reason, tenantId, userId));
        }
    }
}