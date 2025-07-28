namespace WellnessSpa.API.Interfaces.Common
{
    public interface IPaginatedResult<T> : IApiResult<IEnumerable<T>>
    {
        int CurrentPage { get; set; }
        int PageSize { get; set; }
        int TotalPages { get; set; }
        int TotalCount { get; set; }
        bool HasPrevious { get; }
        bool HasNext { get; }
    }
}