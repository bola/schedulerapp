using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Controllers.Base;
using WellnessSpa.API.Controllers.Common;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.API.Interfaces.Controllers;
using WellnessSpa.Business.DTOs.Requests;
using WellnessSpa.Business.DTOs.Responses;
using WellnessSpa.Core.Interfaces.Business;

namespace WellnessSpa.API.Controllers.Controllers
{
    [Route("api/v{version:apiVersion}/bookings")]
    public class BookingController : BaseController
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<ActionResult<IApiResult<BookingResponse>>> CreateBookingAsync(CreateBookingRequest request)
        {
            try
            {
                // Map the request to a Booking entity
                var booking = new WellnessSpa.Core.Entities.Bookings.Booking
                {
                    TenantId = TenantId,
                    ClientId = request.ClientId,
                    ServiceId = request.ServiceId,
                    StaffId = request.StaffId,
                    BookingDate = request.BookingDate,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    BookingStatus = WellnessSpa.Core.Entities.Enums.BookingStatus.Scheduled,
                    CreatedBy = UserId,
                    ModifiedBy = UserId
                };
                
                var result = await _bookingService.CreateBookingAsync(booking);
                
                // Map to response (simplified)
                var response = new BookingResponse
                {
                    BookingId = result.BookingId,
                    ClientId = result.ClientId,
                    ServiceId = result.ServiceId,
                    StaffId = result.StaffId,
                    BookingDate = result.BookingDate,
                    StartTime = result.StartTime,
                    EndTime = result.EndTime,
                    BookingStatus = result.BookingStatus,
                    BookingStatusText = result.BookingStatus.ToString()
                };
                
                return Success(response, "Booking created successfully");
            }
            catch (Exception ex)
            {
                return Error<BookingResponse>(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IApiResult<BookingResponse>>> GetBookingAsync(int id)
        {
            try
            {
                var result = await _bookingService.GetBookingByIdAsync(id, TenantId);
                if (result == null)
                    return NotFound<BookingResponse>("Booking not found");
                
                // Map to response
                var response = new BookingResponse
                {
                    BookingId = result.BookingId,
                    ClientId = result.ClientId,
                    ServiceId = result.ServiceId,
                    StaffId = result.StaffId,
                    BookingDate = result.BookingDate,
                    StartTime = result.StartTime,
                    EndTime = result.EndTime,
                    BookingStatus = result.BookingStatus,
                    BookingStatusText = result.BookingStatus.ToString()
                };
                
                return Success(response);
            }
            catch (Exception ex)
            {
                return Error<BookingResponse>(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IPaginatedResult<BookingResponse>>> GetBookingsAsync(int page = 1, int size = 10)
        {
            try
            {
                var (bookings, totalCount) = await _bookingService.GetBookingsAsync(TenantId, page, size);
                
                // Map to response
                var responses = bookings.Select(b => new BookingResponse
                {
                    BookingId = b.BookingId,
                    ClientId = b.ClientId,
                    ServiceId = b.ServiceId,
                    StaffId = b.StaffId,
                    BookingDate = b.BookingDate,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    BookingStatus = b.BookingStatus,
                    BookingStatusText = b.BookingStatus.ToString()
                });
                
                return Paginated(responses, page, size, totalCount);
            }
            catch (Exception ex)
            {
                return BadRequest(PaginatedResult<BookingResponse>.ErrorResult(ex.Message));
            }
        }

        [HttpGet("today")]
        public async Task<ActionResult<IApiResult<IEnumerable<BookingResponse>>>> GetTodaysBookingsAsync()
        {
            try
            {
                var bookings = await _bookingService.GetBookingsByDateAsync(DateTime.Today, TenantId);
                
                // Map to response
                var responses = bookings.Select(b => new BookingResponse
                {
                    BookingId = b.BookingId,
                    ClientId = b.ClientId,
                    ServiceId = b.ServiceId,
                    StaffId = b.StaffId,
                    BookingDate = b.BookingDate,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    BookingStatus = b.BookingStatus,
                    BookingStatusText = b.BookingStatus.ToString()
                });
                
                return Success(responses);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<BookingResponse>>(ex.Message);
            }
        }

        [HttpGet("date-range")]
        public async Task<ActionResult<IApiResult<IEnumerable<BookingResponse>>>> GetBookingsByDateRangeAsync(
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate)
        {
            try
            {
                var bookings = await _bookingService.GetBookingsByDateRangeAsync(TenantId, startDate, endDate);
                
                // Map to response
                var responses = bookings.Select(b => new BookingResponse
                {
                    BookingId = b.BookingId,
                    ClientId = b.ClientId,
                    ServiceId = b.ServiceId,
                    StaffId = b.StaffId,
                    BookingDate = b.BookingDate,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    BookingStatus = b.BookingStatus,
                    BookingStatusText = b.BookingStatus.ToString()
                });
                
                return Success(responses);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<BookingResponse>>(ex.Message);
            }
        }

        [HttpGet("staff/{staffId}")]
        public async Task<ActionResult<IApiResult<IEnumerable<BookingResponse>>>> GetBookingsByStaffAsync(
            int staffId, 
            [FromQuery] DateTime date)
        {
            try
            {
                var bookings = await _bookingService.GetBookingsByStaffAsync(staffId, date, TenantId);
                
                // Map to response
                var responses = bookings.Select(b => new BookingResponse
                {
                    BookingId = b.BookingId,
                    ClientId = b.ClientId,
                    ServiceId = b.ServiceId,
                    StaffId = b.StaffId,
                    BookingDate = b.BookingDate,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    BookingStatus = b.BookingStatus,
                    BookingStatusText = b.BookingStatus.ToString()
                });
                
                return Success(responses);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<BookingResponse>>(ex.Message);
            }
        }

        [HttpGet("client/{clientId}")]
        public async Task<ActionResult<IApiResult<IEnumerable<BookingResponse>>>> GetBookingsByClientAsync(int clientId)
        {
            try
            {
                var bookings = await _bookingService.GetBookingsByClientAsync(clientId, TenantId);
                
                // Map to response
                var responses = bookings.Select(b => new BookingResponse
                {
                    BookingId = b.BookingId,
                    ClientId = b.ClientId,
                    ServiceId = b.ServiceId,
                    StaffId = b.StaffId,
                    BookingDate = b.BookingDate,
                    StartTime = b.StartTime,
                    EndTime = b.EndTime,
                    BookingStatus = b.BookingStatus,
                    BookingStatusText = b.BookingStatus.ToString()
                });
                
                return Success(responses);
            }
            catch (Exception ex)
            {
                return Error<IEnumerable<BookingResponse>>(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IApiResult<BookingResponse>>> UpdateBookingAsync(int id, CreateBookingRequest request)
        {
            try
            {
                // Map the request to a Booking entity
                var booking = new WellnessSpa.Core.Entities.Bookings.Booking
                {
                    BookingId = id,
                    TenantId = TenantId,
                    ClientId = request.ClientId,
                    ServiceId = request.ServiceId,
                    StaffId = request.StaffId,
                    BookingDate = request.BookingDate,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    ModifiedBy = UserId
                };
                
                var result = await _bookingService.UpdateBookingAsync(booking);
                
                // Map to response
                var response = new BookingResponse
                {
                    BookingId = result.BookingId,
                    ClientId = result.ClientId,
                    ServiceId = result.ServiceId,
                    StaffId = result.StaffId,
                    BookingDate = result.BookingDate,
                    StartTime = result.StartTime,
                    EndTime = result.EndTime,
                    BookingStatus = result.BookingStatus,
                    BookingStatusText = result.BookingStatus.ToString()
                };
                
                return Success(response, "Booking updated successfully");
            }
            catch (Exception ex)
            {
                return Error<BookingResponse>(ex.Message);
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult<IApiResult>> UpdateBookingStatusAsync(int id, [FromBody] int status)
        {
            try
            {
                var bookingStatus = (WellnessSpa.Core.Entities.Enums.BookingStatus)status;
                await _bookingService.UpdateBookingStatusAsync(id, bookingStatus, TenantId, UserId);
                return Success("Booking status updated successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpPost("{id}/cancel")]
        public async Task<ActionResult<IApiResult>> CancelBookingAsync(int id, [FromBody] string reason)
        {
            try
            {
                await _bookingService.CancelBookingAsync(id, reason, TenantId, UserId);
                return Success("Booking cancelled successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<IApiResult>> DeleteBookingAsync(int id)
        {
            try
            {
                await _bookingService.DeleteBookingAsync(id, TenantId, UserId);
                return Success("Booking deleted successfully");
            }
            catch (Exception ex)
            {
                return Error(ex.Message);
            }
        }

        [HttpGet("check-availability")]
        public async Task<ActionResult<IApiResult<bool>>> CheckAvailabilityAsync(
            [FromQuery] int serviceId,
            [FromQuery] int staffId,
            [FromQuery] DateTime date,
            [FromQuery] string time)
        {
            try
            {
                var result = await _bookingService.CheckAvailabilityAsync(serviceId, staffId, date, time, TenantId);
                return Success(result);
            }
            catch (Exception ex)
            {
                return Error<bool>(ex.Message);
            }
        }
    }
}