namespace LoanManagement.API.Common;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Data { get; }
    public string Message { get; }
    public int StatusCode { get; }

    private Result(bool isSuccess, T? data, string message, int statusCode)
    {
        IsSuccess = isSuccess;
        Data = data;
        Message = message;
        StatusCode = statusCode;
    }

    public static Result<T> Success(T data, string message = "Success", int code = 200)
        => new(true, data, message, code);

    public static Result<T> NotFound(string message = "Data not found")
        => new(false, default, message, 404);

    public static Result<T> BadRequest(string message = "Invalid request")
        => new(false, default, message, 400);

    public static Result<T> Conflict(string message = "Data already exists")
        => new(false, default, message, 409);
}
