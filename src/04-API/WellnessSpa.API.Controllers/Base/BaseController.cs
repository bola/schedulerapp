using Microsoft.AspNetCore.Mvc;
using WellnessSpa.API.Controllers.Common;
using WellnessSpa.API.Interfaces.Common;
using Asp.Versioning;

namespace WellnessSpa.API.Controllers.Base
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public abstract class BaseController : ControllerBase
    {
        protected int TenantId => GetTenantId();
        protected string UserId => GetUserId();

        private int GetTenantId()
        {
            // Extract tenant ID from JWT claims or header
            var tenantClaim = User.FindFirst("TenantId")?.Value;
            if (int.TryParse(tenantClaim, out var tenantId))
                return tenantId;
            
            // Fallback to header
            if (Request.Headers.TryGetValue("X-Tenant-Id", out var headerValue) && 
                int.TryParse(headerValue.FirstOrDefault(), out var headerTenantId))
                return headerTenantId;
            
            throw new UnauthorizedAccessException("Tenant ID not found in request");
        }

        private string GetUserId()
        {
            return User.FindFirst("UserId")?.Value ?? 
                   User.FindFirst("sub")?.Value ?? 
                   "system";
        }

        protected ActionResult<IApiResult<T>> Success<T>(T data, string message = "Operation completed successfully")
        {
            return Ok(ApiResult<T>.SuccessResult(data, message));
        }

        protected ActionResult<IApiResult> Success(string message = "Operation completed successfully")
        {
            return Ok(ApiResult.SuccessResult(message));
        }

        protected ActionResult<IApiResult<T>> Error<T>(string message, IEnumerable<string>? errors = null)
        {
            return BadRequest(ApiResult<T>.ErrorResult(message, errors));
        }

        protected ActionResult<IApiResult> Error(string message, IEnumerable<string>? errors = null)
        {
            return BadRequest(ApiResult.ErrorResult(message, errors));
        }

        protected ActionResult<IPaginatedResult<T>> Paginated<T>(IEnumerable<T> data, int page, int size, int totalCount, string message = "Data retrieved successfully")
        {
            return Ok(PaginatedResult<T>.Create(data, page, size, totalCount, message));
        }

        protected ActionResult<IApiResult<T>> NotFound<T>(string message = "Resource not found")
        {
            return NotFound(ApiResult<T>.ErrorResult(message));
        }

        protected ActionResult<IApiResult> NotFoundResult(string message = "Resource not found")
        {
            return NotFound(ApiResult.ErrorResult(message));
        }
    }
}