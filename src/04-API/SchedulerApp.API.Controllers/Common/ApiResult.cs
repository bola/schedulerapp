using WellnessSpa.API.Interfaces.Common;

namespace WellnessSpa.API.Controllers.Common
{
    public class ApiResult<T> : IApiResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public IEnumerable<string>? Errors { get; set; }

        public static ApiResult<T> SuccessResult(T data, string message = "Operation completed successfully")
        {
            return new ApiResult<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResult<T> ErrorResult(string message, IEnumerable<string>? errors = null)
        {
            return new ApiResult<T>
            {
                Success = false,
                Message = message,
                Errors = errors
            };
        }
    }

    public class ApiResult : ApiResult<object>, IApiResult
    {
        public static ApiResult SuccessResult(string message = "Operation completed successfully")
        {
            return new ApiResult
            {
                Success = true,
                Message = message
            };
        }

        public static new ApiResult ErrorResult(string message, IEnumerable<string>? errors = null)
        {
            return new ApiResult
            {
                Success = false,
                Message = message,
                Errors = errors
            };
        }
    }
}