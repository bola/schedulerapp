using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using WellnessSpa.Core.Entities.Bookings;
using WellnessSpa.Core.Enums;
using WellnessSpa.Data.Repositories;
using WellnessSpa.Tests.Integration.Infrastructure;
using Xunit;

namespace WellnessSpa.Tests.Integration.Repositories
{
    public class BookingRepositoryIntegrationTests : IClassFixture<TestWebApplicationFactory<Program>>
    {
        private readonly TestWebApplicationFactory<Program> _factory;

        public BookingRepositoryIntegrationTests(TestWebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        private WellnessSpaDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<WellnessSpaDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var context = new WellnessSpaDbContext(options);
            
            // Seed test data
            SeedTestData(context);
            
            return context;
        }

        private static void SeedTestData(WellnessSpaDbContext context)
        {
            var tenant = new Tenant
            {
                TenantId = 1,
                Name = "Test Spa",
                SubdomainId = "test-spa",
                IsActive = true,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system"
            };

            var client = new Client
            {
                ClientId = 1,
                TenantId = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Phone = "+1234567890",
                Status = (int)EntityStatus.Active,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system"
            };

            var staff = new Staff
            {
                StaffId = 1,
                TenantId = 1,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                Phone = "+1234567891",
                Position = "Massage Therapist",
                Status = (int)EntityStatus.Active,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system"
            };

            var service = new Service
            {
                ServiceId = 1,
                TenantId = 1,
                Name = "Deep Tissue Massage",
                Description = "60-minute deep tissue massage",
                Duration = 60,
                Price = 100.00m,
                Status = (int)EntityStatus.Active,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system"
            };

            var resource = new Resource
            {
                ResourceId = 1,
                TenantId = 1,
                Name = "Massage Room 1",
                ResourceType = "Room",
                IsActive = true,
                Status = (int)EntityStatus.Active,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = "system"
            };

            context.Tenants.Add(tenant);
            context.Clients.Add(client);
            context.Staff.Add(staff);
            context.Services.Add(service);
            context.Resources.Add(resource);
            context.SaveChanges();
        }

        [Fact]
        public async Task CreateAsync_ValidBooking_ReturnsCreatedBooking()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new BookingRepository(context);

            var booking = new Booking
            {
                TenantId = 1,
                ClientId = 1,
                StaffId = 1,
                ServiceId = 1,
                ResourceId = 1,
                BookingDate = DateTime.Today.AddDays(1),
                StartTime = new TimeSpan(10, 0, 0),
                Duration = 60,
                BookingStatus = (int)BookingStatus.Scheduled,
                CreatedBy = "test-user"
            };

            // Act
            var result = await repository.CreateAsync(booking);

            // Assert
            result.Should().NotBeNull();
            result.BookingId.Should().BeGreaterThan(0);
            result.TenantId.Should().Be(1);
            result.ClientId.Should().Be(1);
            result.StaffId.Should().Be(1);
            result.ServiceId.Should().Be(1);
            result.ResourceId.Should().Be(1);
        }

        [Fact]
        public async Task GetByIdAsync_ValidId_ReturnsBooking()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new BookingRepository(context);

            var booking = new Booking
            {
                TenantId = 1,
                ClientId = 1,
                StaffId = 1,
                ServiceId = 1,
                ResourceId = 1,
                BookingDate = DateTime.Today.AddDays(1),
                StartTime = new TimeSpan(10, 0, 0),
                Duration = 60,
                BookingStatus = (int)BookingStatus.Scheduled,
                CreatedBy = "test-user"
            };

            var createdBooking = await repository.CreateAsync(booking);

            // Act
            var result = await repository.GetByIdAsync(createdBooking.BookingId, 1);

            // Assert
            result.Should().NotBeNull();
            result!.BookingId.Should().Be(createdBooking.BookingId);
            result.TenantId.Should().Be(1);
        }

        [Fact]
        public async Task GetByIdAsync_InvalidId_ReturnsNull()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new BookingRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999, 1);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetByDateRangeAsync_ValidRange_ReturnsBookings()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new BookingRepository(context);

            var startDate = DateTime.Today;
            var endDate = DateTime.Today.AddDays(7);

            // Create bookings within the range
            for (int i = 1; i <= 3; i++)
            {
                var booking = new Booking
                {
                    TenantId = 1,
                    ClientId = 1,
                    StaffId = 1,
                    ServiceId = 1,
                    ResourceId = 1,
                    BookingDate = DateTime.Today.AddDays(i),
                    StartTime = new TimeSpan(10 + i, 0, 0),
                    Duration = 60,
                    BookingStatus = (int)BookingStatus.Scheduled,
                    CreatedBy = "test-user"
                };

                await repository.CreateAsync(booking);
            }

            // Act
            var result = await repository.GetByDateRangeAsync(1, startDate, endDate);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(3);
            result.All(b => b.BookingDate >= startDate && b.BookingDate <= endDate).Should().BeTrue();
        }

        [Fact]
        public async Task GetByStaffIdAsync_ValidStaffId_ReturnsStaffBookings()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new BookingRepository(context);

            var date = DateTime.Today.AddDays(1);

            // Create bookings for staff member 1
            for (int i = 1; i <= 2; i++)
            {
                var booking = new Booking
                {
                    TenantId = 1,
                    ClientId = 1,
                    StaffId = 1,
                    ServiceId = 1,
                    ResourceId = 1,
                    BookingDate = date,
                    StartTime = new TimeSpan(10 + i, 0, 0),
                    Duration = 60,
                    BookingStatus = (int)BookingStatus.Scheduled,
                    CreatedBy = "test-user"
                };

                await repository.CreateAsync(booking);
            }

            // Act
            var result = await repository.GetByStaffIdAsync(1, 1, date);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.All(b => b.StaffId == 1).Should().BeTrue();
            result.All(b => b.BookingDate == date).Should().BeTrue();
        }

        [Fact]
        public async Task IsStaffAvailableAsync_NoConflict_ReturnsTrue()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new BookingRepository(context);

            var date = DateTime.Today.AddDays(1);
            var startTime = new TimeSpan(10, 0, 0);
            var endTime = new TimeSpan(11, 0, 0);

            // Act
            var result = await repository.IsStaffAvailableAsync(1, 1, date, startTime, endTime);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task IsStaffAvailableAsync_HasConflict_ReturnsFalse()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new BookingRepository(context);

            var date = DateTime.Today.AddDays(1);
            var startTime = new TimeSpan(10, 0, 0);
            var endTime = new TimeSpan(11, 0, 0);

            // Create a conflicting booking
            var existingBooking = new Booking
            {
                TenantId = 1,
                ClientId = 1,
                StaffId = 1,
                ServiceId = 1,
                ResourceId = 1,
                BookingDate = date,
                StartTime = new TimeSpan(10, 30, 0), // Overlaps with our test time
                Duration = 60,
                BookingStatus = (int)BookingStatus.Scheduled,
                CreatedBy = "test-user"
            };

            await repository.CreateAsync(existingBooking);

            // Act
            var result = await repository.IsStaffAvailableAsync(1, 1, date, startTime, endTime);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task IsResourceAvailableAsync_NoConflict_ReturnsTrue()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new BookingRepository(context);

            var date = DateTime.Today.AddDays(1);
            var startTime = new TimeSpan(14, 0, 0);
            var endTime = new TimeSpan(15, 0, 0);

            // Act
            var result = await repository.IsResourceAvailableAsync(1, 1, date, startTime, endTime);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task GetTodaysBookingsAsync_HasBookings_ReturnsBookings()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new BookingRepository(context);

            // Create bookings for today
            for (int i = 1; i <= 2; i++)
            {
                var booking = new Booking
                {
                    TenantId = 1,
                    ClientId = 1,
                    StaffId = 1,
                    ServiceId = 1,
                    ResourceId = 1,
                    BookingDate = DateTime.Today,
                    StartTime = new TimeSpan(10 + i, 0, 0),
                    Duration = 60,
                    BookingStatus = (int)BookingStatus.Scheduled,
                    CreatedBy = "test-user"
                };

                await repository.CreateAsync(booking);
            }

            // Act
            var result = await repository.GetTodaysBookingsAsync(1);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.All(b => b.BookingDate == DateTime.Today).Should().BeTrue();
        }

        [Fact]
        public async Task UpdateAsync_ValidBooking_UpdatesSuccessfully()
        {
            // Arrange
            using var context = CreateContext();
            var repository = new BookingRepository(context);

            var booking = new Booking
            {
                TenantId = 1,
                ClientId = 1,
                StaffId = 1,
                ServiceId = 1,
                ResourceId = 1,
                BookingDate = DateTime.Today.AddDays(1),
                StartTime = new TimeSpan(10, 0, 0),
                Duration = 60,
                BookingStatus = (int)BookingStatus.Scheduled,
                CreatedBy = "test-user"
            };

            var createdBooking = await repository.CreateAsync(booking);

            // Act
            createdBooking.BookingStatus = (int)BookingStatus.Confirmed;
            createdBooking.ModifiedBy = "test-user";
            createdBooking.ModifiedOn = DateTime.UtcNow;

            var result = await repository.UpdateAsync(createdBooking);

            // Assert
            result.Should().BeTrue();

            var updatedBooking = await repository.GetByIdAsync(createdBooking.BookingId, 1);
            updatedBooking!.BookingStatus.Should().Be((int)BookingStatus.Confirmed);
        }
    }
}