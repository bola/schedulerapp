using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using WellnessSpa.API.Controllers.Common;
using WellnessSpa.API.Controllers.Services;
using WellnessSpa.API.Interfaces.Common;
using Asp.Versioning;

namespace WellnessSpa.API.Controllers.Base
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [Authorize]
    public abstract class BaseController : ControllerBase
    {
        private readonly ITenantContext _tenantContext;

        protected BaseController()
        {
            // Constructor injection will be handled by derived controllers
        }

        protected BaseController(ITenantContext tenantContext)
        {
            _tenantContext = tenantContext;
        }

        protected int TenantId => GetTenantId();
        protected string UserId => GetUserId();
        protected string? Subdomain => _tenantContext?.Subdomain;

        private int GetTenantId()
        {
            // First priority: Use resolved tenant from middleware
            if (_tenantContext?.IsResolved == true && _tenantContext.TenantId.HasValue)
            {
                return _tenantContext.TenantId.Value;
            }

            // Fallback 1: Extract tenant ID from JWT claims
            var tenantClaim = User.FindFirst("tenant_id")?.Value;
            if (int.TryParse(tenantClaim, out var tenantId))
                return tenantId;
            
            // Fallback 2: Try X-Tenant-Id header
            if (Request.Headers.TryGetValue("X-Tenant-Id", out var headerValue) && 
                int.TryParse(headerValue.FirstOrDefault(), out var headerTenantId))
                return headerTenantId;
            
            // Fallback 3: Default tenant for development
            return 1;
        }

        private string GetUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? 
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