using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Interfaces.Common;
using WellnessSpa.Business.DTOs.Requests;
using WellnessSpa.Business.DTOs.Responses;

namespace WellnessSpa.API.Interfaces.Controllers
{
    public interface IBookingController
    {
        Task<ActionResult<IApiResult<BookingResponse>>> CreateBookingAsync(CreateBookingRequest request);
        Task<ActionResult<IApiResult<BookingResponse>>> GetBookingAsync(int id);
        Task<ActionResult<IPaginatedResult<BookingResponse>>> GetBookingsAsync(int page = 1, int size = 10);
        Task<ActionResult<IApiResult<IEnumerable<BookingResponse>>>> GetTodaysBookingsAsync();
        Task<ActionResult<IApiResult<IEnumerable<BookingResponse>>>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<ActionResult<IApiResult<IEnumerable<BookingResponse>>>> GetBookingsByStaffAsync(int staffId, DateTime date);
        Task<ActionResult<IApiResult<IEnumerable<BookingResponse>>>> GetBookingsByClientAsync(int clientId);
        Task<ActionResult<IApiResult<BookingResponse>>> UpdateBookingAsync(int id, CreateBookingRequest request);
        Task<ActionResult<IApiResult>> UpdateBookingStatusAsync(int id, int status);
        Task<ActionResult<IApiResult>> CancelBookingAsync(int id, string reason);
        Task<ActionResult<IApiResult>> DeleteBookingAsync(int id);
        Task<ActionResult<IApiResult<bool>>> CheckAvailabilityAsync(int serviceId, int staffId, DateTime date, string time);
    }
}