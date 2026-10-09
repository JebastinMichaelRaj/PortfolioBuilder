using PortfolioBuilder.Core.Enums;

namespace PortfolioBuilder.Core.Models
{
    /// <summary>Standard AJAX/API response envelope.</summary>
    public class ApiResponse
    {
        public bool   Success { get; set; }
        public string Message { get; set; }
        public object Data    { get; set; }

        public static ApiResponse Ok(string message = "Success", object data = null)
            => new() { Success = true,  Message = message, Data = data };

        public static ApiResponse Fail(string message = "An error occurred.")
            => new() { Success = false, Message = message };
    }

    public class ApiResponse<T> : ApiResponse
    {
        public new T Data { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "Success")
            => new() { Success = true,  Message = message, Data = data };

        public static new ApiResponse<T> Fail(string message)
            => new() { Success = false, Message = message };
    }

    /// <summary>Paged result wrapper for table/list endpoints.</summary>
    public class PagedResult<T>
    {
        public IEnumerable<T> Items      { get; set; }
        public int            TotalCount { get; set; }
        public int            PageNumber { get; set; }
        public int            PageSize   { get; set; }
        public int            TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool           HasPrev    => PageNumber > 1;
        public bool           HasNext    => PageNumber < TotalPages;
    }
}
