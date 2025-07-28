using AutoFixture;
using AutoFixture.Xunit2;
using FluentAssertions;
using Moq;
using WellnessSpa.Business.DTOs.Requests;
using WellnessSpa.Business.Services;
using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Core.Entities.Clients;
using WellnessSpa.Core.Entities.Services;
using WellnessSpa.Core.Entities.Staff;
using WellnessSpa.Data.Interfaces;
using Xunit;

namespace WellnessSpa.Tests.Unit.Services
{
    public class BookingServiceTests
    {
        private readonly Mock<IBookingRepository> _mockBookingRepository;
        private readonly Mock<IClientRepository> _mockClientRepository;
        private readonly Mock<IStaffRepository> _mockStaffRepository;
        private readonly Mock<IServiceRepository> _mockServiceRepository;
        private readonly BookingService _bookingService;
        private readonly IFixture _fixture;

        public BookingServiceTests()
        {
            _mockBookingRepository = new Mock<IBookingRepository>();
            _mockClientRepository = new Mock<IClientRepository>();
            _mockStaffRepository = new Mock<IStaffRepository>();
            _mockServiceRepository = new Mock<IServiceRepository>();
            
            _bookingService = new BookingService(
                _mockBookingRepository.Object,
                _mockClientRepository.Object,
                _mockStaffRepository.Object,
                _mockServiceRepository.Object
            );

            _fixture = new Fixture();
            _fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(b => _fixture.Behaviors.Remove(b));
            _fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        }

        [Theory]
        [AutoData]
        public async Task CreateBookingAsync_ValidRequest_ReturnsBookingResponse(
            CreateBookingRequest request,
            Client client,
            Staff staff,
            Service service)
        {
            // Arrange
            var tenantId = 1;
            var userId = "test-user";
            var booking = _fixture.Build<Booking>()
                .With(b => b.TenantId, tenantId)
                .With(b => b.ClientId, request.ClientId)
                .With(b => b.StaffId, request.StaffId)
                .With(b => b.ServiceId, request.ServiceId)
                .Create();

            _mockClientRepository.Setup(x => x.GetByIdAsync(request.ClientId, tenantId))
                .ReturnsAsync(client);
            _mockStaffRepository.Setup(x => x.GetByIdAsync(request.StaffId, tenantId))
                .ReturnsAsync(staff);
            _mockServiceRepository.Setup(x => x.GetByIdAsync(request.ServiceId, tenantId))
                .ReturnsAsync(service);
            _mockBookingRepository.Setup(x => x.IsStaffAvailableAsync(tenantId, request.StaffId, request.BookingDate, request.StartTime, It.IsAny<TimeSpan>()))
                .ReturnsAsync(true);
            _mockBookingRepository.Setup(x => x.IsResourceAvailableAsync(tenantId, request.ResourceId, request.BookingDate, request.StartTime, It.IsAny<TimeSpan>()))
                .ReturnsAsync(true);
            _mockBookingRepository.Setup(x => x.CreateAsync(It.IsAny<Booking>()))
                .ReturnsAsync(booking);

            // Act
            var result = await _bookingService.CreateBookingAsync(request, tenantId, userId);

            // Assert
            result.Should().NotBeNull();
            result.BookingId.Should().Be(booking.BookingId);
            result.ClientName.Should().Be(client.FirstName + " " + client.LastName);
            result.StaffName.Should().Be(staff.FirstName + " " + staff.LastName);
            result.ServiceName.Should().Be(service.Name);
        }

        [Theory]
        [AutoData]
        public async Task CreateBookingAsync_ClientNotFound_ThrowsException(CreateBookingRequest request)
        {
            // Arrange
            var tenantId = 1;
            var userId = "test-user";

            _mockClientRepository.Setup(x => x.GetByIdAsync(request.ClientId, tenantId))
                .ReturnsAsync((Client?)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => 
                _bookingService.CreateBookingAsync(request, tenantId, userId));
        }

        [Theory]
        [AutoData]
        public async Task CreateBookingAsync_StaffNotAvailable_ThrowsException(
            CreateBookingRequest request,
            Client client,
            Staff staff,
            Service service)
        {
            // Arrange
            var tenantId = 1;
            var userId = "test-user";

            _mockClientRepository.Setup(x => x.GetByIdAsync(request.ClientId, tenantId))
                .ReturnsAsync(client);
            _mockStaffRepository.Setup(x => x.GetByIdAsync(request.StaffId, tenantId))
                .ReturnsAsync(staff);
            _mockServiceRepository.Setup(x => x.GetByIdAsync(request.ServiceId, tenantId))
                .ReturnsAsync(service);
            _mockBookingRepository.Setup(x => x.IsStaffAvailableAsync(tenantId, request.StaffId, request.BookingDate, request.StartTime, It.IsAny<TimeSpan>()))
                .ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _bookingService.CreateBookingAsync(request, tenantId, userId));
        }

        [Theory]
        [AutoData]
        public async Task GetBookingAsync_ValidId_ReturnsBookingResponse(Booking booking, Client client, Staff staff, Service service)
        {
            // Arrange
            var tenantId = 1;
            booking.TenantId = tenantId;

            _mockBookingRepository.Setup(x => x.GetByIdAsync(booking.BookingId, tenantId))
                .ReturnsAsync(booking);
            _mockClientRepository.Setup(x => x.GetByIdAsync(booking.ClientId, tenantId))
                .ReturnsAsync(client);
            _mockStaffRepository.Setup(x => x.GetByIdAsync(booking.StaffId, tenantId))
                .ReturnsAsync(staff);
            _mockServiceRepository.Setup(x => x.GetByIdAsync(booking.ServiceId, tenantId))
                .ReturnsAsync(service);

            // Act
            var result = await _bookingService.GetBookingAsync(booking.BookingId, tenantId);

            // Assert
            result.Should().NotBeNull();
            result!.BookingId.Should().Be(booking.BookingId);
            result.ClientName.Should().Be(client.FirstName + " " + client.LastName);
            result.StaffName.Should().Be(staff.FirstName + " " + staff.LastName);
            result.ServiceName.Should().Be(service.Name);
        }

        [Theory]
        [AutoData]
        public async Task GetBookingAsync_InvalidId_ReturnsNull(int bookingId)
        {
            // Arrange
            var tenantId = 1;

            _mockBookingRepository.Setup(x => x.GetByIdAsync(bookingId, tenantId))
                .ReturnsAsync((Booking?)null);

            // Act
            var result = await _bookingService.GetBookingAsync(bookingId, tenantId);

            // Assert
            result.Should().BeNull();
        }

        [Theory]
        [AutoData]
        public async Task CheckAvailabilityAsync_StaffAndResourceAvailable_ReturnsTrue(
            int staffId, int resourceId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            // Arrange
            var tenantId = 1;

            _mockBookingRepository.Setup(x => x.IsStaffAvailableAsync(tenantId, staffId, date, startTime, endTime))
                .ReturnsAsync(true);
            _mockBookingRepository.Setup(x => x.IsResourceAvailableAsync(tenantId, resourceId, date, startTime, endTime))
                .ReturnsAsync(true);

            // Act
            var result = await _bookingService.CheckAvailabilityAsync(tenantId, staffId, resourceId, date, startTime, endTime);

            // Assert
            result.Should().BeTrue();
        }

        [Theory]
        [AutoData]
        public async Task CheckAvailabilityAsync_StaffNotAvailable_ReturnsFalse(
            int staffId, int resourceId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            // Arrange
            var tenantId = 1;

            _mockBookingRepository.Setup(x => x.IsStaffAvailableAsync(tenantId, staffId, date, startTime, endTime))
                .ReturnsAsync(false);
            _mockBookingRepository.Setup(x => x.IsResourceAvailableAsync(tenantId, resourceId, date, startTime, endTime))
                .ReturnsAsync(true);

            // Act
            var result = await _bookingService.CheckAvailabilityAsync(tenantId, staffId, resourceId, date, startTime, endTime);

            // Assert
            result.Should().BeFalse();
        }

        [Theory]
        [AutoData]
        public async Task GetTodaysBookingsAsync_HasBookings_ReturnsBookings(List<Booking> bookings)
        {
            // Arrange
            var tenantId = 1;
            bookings.ForEach(b => b.TenantId = tenantId);

            _mockBookingRepository.Setup(x => x.GetTodaysBookingsAsync(tenantId))
                .ReturnsAsync(bookings);

            // Act
            var result = await _bookingService.GetTodaysBookingsAsync(tenantId);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(bookings.Count);
        }
    }
}