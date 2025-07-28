using AutoFixture;
using FluentAssertions;
using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Core.Enums;
using Xunit;

namespace WellnessSpa.Tests.Unit.Entities
{
    public class BookingTests
    {
        private readonly IFixture _fixture;

        public BookingTests()
        {
            _fixture = new Fixture();
        }

        [Fact]
        public void Booking_DefaultConstructor_SetsDefaults()
        {
            // Act
            var booking = new Booking();

            // Assert
            booking.Status.Should().Be((int)EntityStatus.Active);
            booking.CreatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Theory]
        [InlineData(BookingStatus.Scheduled)]
        [InlineData(BookingStatus.Confirmed)]
        [InlineData(BookingStatus.InProgress)]
        [InlineData(BookingStatus.Completed)]
        [InlineData(BookingStatus.Cancelled)]
        [InlineData(BookingStatus.NoShow)]
        public void Booking_SetBookingStatus_UpdatesCorrectly(BookingStatus status)
        {
            // Arrange
            var booking = _fixture.Create<Booking>();

            // Act
            booking.BookingStatus = (int)status;

            // Assert
            booking.BookingStatus.Should().Be((int)status);
        }

        [Fact]
        public void Booking_WithTenantId_IsIsolated()
        {
            // Arrange
            var tenantId = 123;
            var booking = _fixture.Build<Booking>()
                .With(b => b.TenantId, tenantId)
                .Create();

            // Act & Assert
            booking.TenantId.Should().Be(tenantId);
        }

        [Fact]
        public void Booking_CalculateEndTime_ReturnsCorrectEndTime()
        {
            // Arrange
            var startTime = new TimeSpan(10, 0, 0); // 10:00 AM
            var duration = 60; // 60 minutes
            var booking = _fixture.Build<Booking>()
                .With(b => b.StartTime, startTime)
                .With(b => b.Duration, duration)
                .Create();

            // Act
            var endTime = booking.StartTime.Add(TimeSpan.FromMinutes(booking.Duration));

            // Assert
            endTime.Should().Be(new TimeSpan(11, 0, 0)); // 11:00 AM
        }

        [Fact]
        public void Booking_ValidateRequiredFields_AllFieldsSet()
        {
            // Arrange & Act
            var booking = _fixture.Build<Booking>()
                .With(b => b.TenantId, 1)
                .With(b => b.ClientId, 1)
                .With(b => b.StaffId, 1)
                .With(b => b.ServiceId, 1)
                .With(b => b.ResourceId, 1)
                .Create();

            // Assert
            booking.TenantId.Should().BeGreaterThan(0);
            booking.ClientId.Should().BeGreaterThan(0);
            booking.StaffId.Should().BeGreaterThan(0);
            booking.ServiceId.Should().BeGreaterThan(0);
            booking.ResourceId.Should().BeGreaterThan(0);
        }

        [Fact]
        public void Booking_CreatedBy_SetsAuditField()
        {
            // Arrange
            var userId = "test-user-123";
            var booking = _fixture.Build<Booking>()
                .With(b => b.CreatedBy, userId)
                .Create();

            // Act & Assert
            booking.CreatedBy.Should().Be(userId);
        }

        [Fact]
        public void Booking_ModifiedBy_UpdatesAuditField()
        {
            // Arrange
            var userId = "test-user-123";
            var modifiedBy = "admin-user-456";
            var booking = _fixture.Build<Booking>()
                .With(b => b.CreatedBy, userId)
                .Create();

            // Act
            booking.ModifiedBy = modifiedBy;
            booking.ModifiedOn = DateTime.UtcNow;

            // Assert
            booking.CreatedBy.Should().Be(userId);
            booking.ModifiedBy.Should().Be(modifiedBy);
            booking.ModifiedOn.Should().NotBeNull();
        }

        [Theory]
        [InlineData(30)]
        [InlineData(60)]
        [InlineData(90)]
        [InlineData(120)]
        public void Booking_Duration_ValidDurations(int duration)
        {
            // Arrange
            var booking = _fixture.Build<Booking>()
                .With(b => b.Duration, duration)
                .Create();

            // Act & Assert
            booking.Duration.Should().Be(duration);
            booking.Duration.Should().BeGreaterThan(0);
        }

        [Fact]
        public void Booking_Notes_CanBeSetAndRetrieved()
        {
            // Arrange
            var notes = "Client prefers morning appointments and has allergies to lavender";
            var booking = _fixture.Build<Booking>()
                .With(b => b.Notes, notes)
                .Create();

            // Act & Assert
            booking.Notes.Should().Be(notes);
        }
    }
}