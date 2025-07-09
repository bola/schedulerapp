using Microsoft.Data.SqlClient;
using System.Net;
using System.Text.Json;
using WellnessSpa.API.Controllers.Common;

namespace WellnessSpa.API.Controllers.Middleware
{
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred while processing the request");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var response = context.Response;
            response.ContentType = "application/json";

            var errorResult = ex switch
            {
                SqlException sqlEx => new ApiResult
                {
                    Success = false,
                    Message = GetSqlErrorMessage(sqlEx),
                    Errors = new[] { $"Database error: {sqlEx.Message}" }
                },
                UnauthorizedAccessException _ => new ApiResult
                {
                    Success = false,
                    Message = "Access denied",
                    Errors = new[] { ex.Message }
                },
                ArgumentException _ => new ApiResult
                {
                    Success = false,
                    Message = "Invalid request",
                    Errors = new[] { ex.Message }
                },
                InvalidOperationException _ => new ApiResult
                {
                    Success = false,
                    Message = "Invalid operation",
                    Errors = new[] { ex.Message }
                },
                TimeoutException _ => new ApiResult
                {
                    Success = false,
                    Message = "Request timeout",
                    Errors = new[] { "The operation took too long to complete" }
                },
                _ => new ApiResult
                {
                    Success = false,
                    Message = "An error occurred while processing your request",
                    Errors = new[] { ex.Message }
                }
            };

            response.StatusCode = ex switch
            {
                UnauthorizedAccessException _ => (int)HttpStatusCode.Unauthorized,
                ArgumentException _ => (int)HttpStatusCode.BadRequest,
                InvalidOperationException _ => (int)HttpStatusCode.BadRequest,
                TimeoutException _ => (int)HttpStatusCode.RequestTimeout,
                SqlException _ => (int)HttpStatusCode.InternalServerError,
                _ => (int)HttpStatusCode.InternalServerError
            };

            var jsonResponse = JsonSerializer.Serialize(errorResult, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await response.WriteAsync(jsonResponse);
        }

        private static string GetSqlErrorMessage(SqlException ex)
        {
            return ex.Number switch
            {
                2 => "Database connection failed. Please check your connection settings.",
                18 => "Login failed. Please check your credentials.",
                2146232060 => "Database connection timeout. Please try again.",
                547 => "Database constraint violation. Please check your data.",
                2627 => "Duplicate entry. This record already exists.",
                _ => "A database error occurred. Please try again or contact support."
            };
        }
    }
}