namespace WellnessSpa.API.Interfaces.Common
{
    public interface IApiResult<T>
    {
        bool Success { get; set; }
        string Message { get; set; }
        T? Data { get; set; }
        IEnumerable<string>? Errors { get; set; }
    }

    public interface IApiResult : IApiResult<object>
    {
    }
}