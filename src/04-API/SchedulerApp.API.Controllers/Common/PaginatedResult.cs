using WellnessSpa.API.Interfaces.Common;

namespace WellnessSpa.API.Controllers.Common
{
    public class PaginatedResult<T> : ApiResult<IEnumerable<T>>, IPaginatedResult<T>
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public bool HasPrevious => CurrentPage > 1;
        public bool HasNext => CurrentPage < TotalPages;

        public static PaginatedResult<T> Create(IEnumerable<T> data, int page, int size, int totalCount, string message = "Data retrieved successfully")
        {
            var totalPages = (int)Math.Ceiling(totalCount / (double)size);
            
            return new PaginatedResult<T>
            {
                Success = true,
                Message = message,
                Data = data,
                CurrentPage = page,
                PageSize = size,
                TotalPages = totalPages,
                TotalCount = totalCount
            };
        }

        public static PaginatedResult<T> ErrorResult(string message, IEnumerable<string>? errors = null)
        {
            return new PaginatedResult<T>
            {
                Success = false,
                Message = message,
                Errors = errors,
                CurrentPage = 0,
                PageSize = 0,
                TotalPages = 0,
                TotalCount = 0
            };
        }
    }
}