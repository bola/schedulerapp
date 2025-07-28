using AutoFixture;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Business.DTOs.Requests;
using WellnessSpa.Business.DTOs.Responses;
using WellnessSpa.Tests.Integration.Infrastructure;
using Xunit;

namespace WellnessSpa.Tests.Integration.Controllers
{
    public class BookingControllerIntegrationTests : IClassFixture<TestWebApplicationFactory<Program>>
    {
        private readonly TestWebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;
        private readonly IFixture _fixture;
        private readonly JsonSerializerOptions _jsonOptions;

        public BookingControllerIntegrationTests(TestWebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
            _fixture = new Fixture();
            
            // Add test tenant header
            _client.DefaultRequestHeaders.Add("X-Tenant-Id", "1");
            
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        [Fact]
        public async Task CreateBooking_ValidRequest_ReturnsCreatedBooking()
        {
            // Arrange
            var request = new CreateBookingRequest
            {
                ClientId = 1,
                StaffId = 1,
                ServiceId = 1,
                ResourceId = 1,
                BookingDate = DateTime.Today.AddDays(1),
                StartTime = new TimeSpan(10, 0, 0),
                Notes = "Test booking"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/bookings", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<BookingResponse>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.ClientName.Should().Be("John Doe");
            result.Data.StaffName.Should().Be("Jane Smith");
            result.Data.ServiceName.Should().Be("Deep Tissue Massage");
        }

        [Fact]
        public async Task CreateBooking_InvalidClient_ReturnsBadRequest()
        {
            // Arrange
            var request = new CreateBookingRequest
            {
                ClientId = 999, // Non-existent client
                StaffId = 1,
                ServiceId = 1,
                ResourceId = 1,
                BookingDate = DateTime.Today.AddDays(1),
                StartTime = new TimeSpan(10, 0, 0)
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/v1/bookings", request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<BookingResponse>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeFalse();
            result.Message.Should().Contain("Client not found");
        }

        [Fact]
        public async Task GetBooking_ValidId_ReturnsBooking()
        {
            // Arrange - First create a booking
            var createRequest = new CreateBookingRequest
            {
                ClientId = 1,
                StaffId = 1,
                ServiceId = 1,
                ResourceId = 1,
                BookingDate = DateTime.Today.AddDays(1),
                StartTime = new TimeSpan(14, 0, 0)
            };

            var createResponse = await _client.PostAsJsonAsync("/api/v1/bookings", createRequest);
            var createContent = await createResponse.Content.ReadAsStringAsync();
            var createResult = JsonSerializer.Deserialize<ApiResult<BookingResponse>>(createContent, _jsonOptions);
            var bookingId = createResult!.Data!.BookingId;

            // Act
            var response = await _client.GetAsync($"/api/v1/bookings/{bookingId}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<BookingResponse>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.Data!.BookingId.Should().Be(bookingId);
        }

        [Fact]
        public async Task GetBooking_InvalidId_ReturnsNotFound()
        {
            // Act
            var response = await _client.GetAsync("/api/v1/bookings/999");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task GetBookings_ReturnsPagedResults()
        {
            // Arrange - Create multiple bookings
            for (int i = 0; i < 3; i++)
            {
                var request = new CreateBookingRequest
                {
                    ClientId = 1,
                    StaffId = 1,
                    ServiceId = 1,
                    ResourceId = 1,
                    BookingDate = DateTime.Today.AddDays(i + 1),
                    StartTime = new TimeSpan(9 + i, 0, 0)
                };

                await _client.PostAsJsonAsync("/api/v1/bookings", request);
            }

            // Act
            var response = await _client.GetAsync("/api/v1/bookings?page=1&size=2");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<PaginatedResult<BookingResponse>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
            result.CurrentPage.Should().Be(1);
            result.PageSize.Should().Be(2);
            result.Data!.Should().HaveCountLessOrEqualTo(2);
        }

        [Fact]
        public async Task GetTodaysBookings_ReturnsBookingsForToday()
        {
            // Arrange - Create a booking for today
            var request = new CreateBookingRequest
            {
                ClientId = 1,
                StaffId = 1,
                ServiceId = 1,
                ResourceId = 1,
                BookingDate = DateTime.Today,
                StartTime = new TimeSpan(16, 0, 0)
            };

            await _client.PostAsJsonAsync("/api/v1/bookings", request);

            // Act
            var response = await _client.GetAsync("/api/v1/bookings/today");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<IEnumerable<BookingResponse>>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().NotBeNull();
        }

        [Fact]
        public async Task CheckAvailability_ValidDateTime_ReturnsAvailability()
        {
            // Act
            var response = await _client.GetAsync(
                "/api/v1/bookings/check-availability?staffId=1&resourceId=1&date=2024-12-25&startTime=10:00:00&endTime=11:00:00");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult<bool>>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Data.Should().BeTrue(); // Should be available since it's a future date
        }

        [Fact]
        public async Task UpdateBookingStatus_ValidBooking_UpdatesStatus()
        {
            // Arrange - Create a booking first
            var createRequest = new CreateBookingRequest
            {
                ClientId = 1,
                StaffId = 1,
                ServiceId = 1,
                ResourceId = 1,
                BookingDate = DateTime.Today.AddDays(1),
                StartTime = new TimeSpan(11, 0, 0)
            };

            var createResponse = await _client.PostAsJsonAsync("/api/v1/bookings", createRequest);
            var createContent = await createResponse.Content.ReadAsStringAsync();
            var createResult = JsonSerializer.Deserialize<ApiResult<BookingResponse>>(createContent, _jsonOptions);
            var bookingId = createResult!.Data!.BookingId;

            // Act
            var response = await _client.PatchAsync($"/api/v1/bookings/{bookingId}/status", 
                JsonContent.Create(2)); // Confirmed status

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Message.Should().Contain("updated successfully");
        }

        [Fact]
        public async Task CancelBooking_ValidBooking_CancelsBooking()
        {
            // Arrange - Create a booking first
            var createRequest = new CreateBookingRequest
            {
                ClientId = 1,
                StaffId = 1,
                ServiceId = 1,
                ResourceId = 1,
                BookingDate = DateTime.Today.AddDays(1),
                StartTime = new TimeSpan(13, 0, 0)
            };

            var createResponse = await _client.PostAsJsonAsync("/api/v1/bookings", createRequest);
            var createContent = await createResponse.Content.ReadAsStringAsync();
            var createResult = JsonSerializer.Deserialize<ApiResult<BookingResponse>>(createContent, _jsonOptions);
            var bookingId = createResult!.Data!.BookingId;

            // Act
            var response = await _client.PostAsync($"/api/v1/bookings/{bookingId}/cancel", 
                JsonContent.Create("Client requested cancellation"));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiResult>(content, _jsonOptions);

            result.Should().NotBeNull();
            result!.Success.Should().BeTrue();
            result.Message.Should().Contain("cancelled successfully");
        }
    }

    // Helper classes for JSON deserialization
    public class ApiResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public IEnumerable<string>? Errors { get; set; }
    }

    public class ApiResult : ApiResult<object>
    {
    }

    public class PaginatedResult<T> : ApiResult<IEnumerable<T>>
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
    }
}