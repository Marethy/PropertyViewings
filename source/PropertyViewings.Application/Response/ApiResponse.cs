namespace PropertyViewings.Application.Response;

public class ApiResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public List<string>? Errors { get; set; }

    public static ApiResponse SuccessResponse(string message, int statusCode = 200) => new()
    {
        IsSuccess = true,
        Message = message,
        StatusCode = statusCode
    };

    public static ApiResponse ErrorResponse(string message, int statusCode) => new()
    {
        IsSuccess = false,
        Message = message,
        StatusCode = statusCode
    };

    public static ApiResponse ValidationErrorResponse(string message, List<string> errors) => new()
    {
        IsSuccess = false,
        Message = message,
        StatusCode = 400,
        Errors = errors
    };
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; set; }

    public static ApiResponse<T> SuccessResponse(T data, string message, int statusCode = 200) => new()
    {
        IsSuccess = true,
        Message = message,
        StatusCode = statusCode,
        Data = data
    };

    public new static ApiResponse<T> ErrorResponse(string message, int statusCode) => new()
    {
        IsSuccess = false,
        Message = message,
        StatusCode = statusCode
    };
}
