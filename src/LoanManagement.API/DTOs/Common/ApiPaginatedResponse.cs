using System.Text.Json.Serialization;

namespace LoanManagement.API.DTOs.Common;

public class ApiPaginatedResponse<T> : ApiResponse<List<T>>
{
    [JsonPropertyOrder(6)]
    public PaginationMeta? Pagination { get; set; }

    public static ApiPaginatedResponse<T> Ok(List<T> data, PaginationMeta pagination, string message = "Success", int code = 200)
    {
        return new ApiPaginatedResponse<T> { Code = code, Success = true, Message = message, Data = data, Pagination = pagination };
    }
}

public class PaginationMeta
{
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public bool HasNext { get; set; }
    public bool HasPrevious { get; set; }
}
