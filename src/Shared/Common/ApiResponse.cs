namespace Common;

// Used when returning data with a response (e.g. a User, a list of Results)
// T is the type of the data being returned, e.g. ApiResponse<UserResponse>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public int StatusCode { get; set; }

    // Creates a success response with data (e.g. after login, after getting a user)
    public static ApiResponse<T> SuccessResponse(T data, string message = "Request successful", int statusCode = 200)
    {
        var response = new ApiResponse<T>();
        response.Success = true;
        response.Message = message;
        response.Data = data;
        response.StatusCode = statusCode;
        return response;
    }

    // Creates an error response with a message (e.g. validation failed, not found)
    public static ApiResponse<T> FailureResponse(string message, List<string>? errors = null, int statusCode = 400)
    {
        var response = new ApiResponse<T>();
        response.Success = false;
        response.Message = message;
        response.Errors = errors ?? new List<string> { message };
        response.StatusCode = statusCode;
        return response;
    }
}

// Used when there is NO data to return (e.g. after a delete, or for error-only responses)
// This is a plain version of ApiResponse<T> without the generic type parameter
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
    public List<string>? Errors { get; set; }
    public int StatusCode { get; set; }

    // Creates a success response with no data payload
    public static ApiResponse SuccessResponse(string message = "Request successful", int statusCode = 200)
    {
        var response = new ApiResponse();
        response.Success = true;
        response.Message = message;
        response.Data = null;
        response.StatusCode = statusCode;
        return response;
    }

    // Creates an error response with no data payload
    public static ApiResponse FailureResponse(string message, List<string>? errors = null, int statusCode = 400)
    {
        var response = new ApiResponse();
        response.Success = false;
        response.Message = message;
        response.Errors = errors ?? new List<string> { message };
        response.StatusCode = statusCode;
        return response;
    }
}
