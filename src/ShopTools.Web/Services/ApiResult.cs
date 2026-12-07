namespace ShopTools.Web.Services;

/* ==========================================================
   API RESULT
   Every call to the API comes back wrapped in one of these,
   win or lose. The pages never have to try/catch, they just
   check IsSuccess and show Data or ErrorMessage.
   ========================================================== */

/// <summary>
/// The outcome of one API call: the data when it worked, a readable message when it didn't.
/// </summary>
public class ApiResult<TData>
{
    public bool IsSuccess { get; init; }

    // null when the request never got an answer (API down, timed out)
    public int? StatusCode { get; init; }

    public TData? Data { get; init; }

    public string? ErrorMessage { get; init; }

    public static ApiResult<TData> Success(int statusCode, TData? data)
    {
        return new ApiResult<TData> { IsSuccess = true, StatusCode = statusCode, Data = data };
    }

    public static ApiResult<TData> Failure(int? statusCode, string errorMessage)
    {
        return new ApiResult<TData> { IsSuccess = false, StatusCode = statusCode, ErrorMessage = errorMessage };
    }
}
