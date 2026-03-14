using System.Text.Json.Serialization;

namespace LoanManagement.API.DTOs.Common;

public class ApiResponse<T>
{
    [JsonPropertyOrder(1)]
    public int Code { get; set; }

    [JsonPropertyOrder(2)]
    public bool Success { get; set; }

    [JsonPropertyOrder(3)]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyOrder(4)]
    public T? Data { get; set; }

    [JsonPropertyOrder(5)]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? Errors { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Success", int code = 200)
    {
        return new ApiResponse<T> { Code = code, Success = true, Message = message, Data = data };
    }

    public static ApiResponse<T> Fail(string message, int code = 400, List<string>? errors = null)
    {
        return new ApiResponse<T> { Code = code, Success = false, Message = message, Errors = errors };
    }
}
