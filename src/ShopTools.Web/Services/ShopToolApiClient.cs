using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ShopTools.Web.Models;

namespace ShopTools.Web.Services;

/* ==========================================================
   SHOP TOOL API CLIENT
   The only place in the app that talks to the API. Every
   page goes through here, so loading, errors and the request
   log all work the same way everywhere.
   ========================================================== */

/// <summary>
/// Calls the Shop Tools API over HTTP and turns every answer (or no answer) into an ApiResult.
/// </summary>
public class ShopToolApiClient
{
    private const string ToolsRoute = "api/tools";

    private readonly HttpClient httpClient;
    private readonly RequestLog requestLog;

    public ShopToolApiClient(HttpClient httpClient, RequestLog requestLog)
    {
        this.httpClient = httpClient;
        this.requestLog = requestLog;
    }

    /* ---------- the four operations (plus get-one) ---------- */

    public Task<ApiResult<List<ShopTool>>> GetAllAsync()
    {
        return SendAsync<List<ShopTool>>(HttpMethod.Get, ToolsRoute, null);
    }

    public Task<ApiResult<ShopTool>> GetByIdAsync(int id)
    {
        return SendAsync<ShopTool>(HttpMethod.Get, $"{ToolsRoute}/{id}", null);
    }

    public Task<ApiResult<ShopTool>> CreateAsync(ShopToolInput input)
    {
        return SendAsync<ShopTool>(HttpMethod.Post, ToolsRoute, input);
    }

    public Task<ApiResult<ShopTool>> UpdateAsync(int id, ShopToolInput input)
    {
        return SendAsync<ShopTool>(HttpMethod.Put, $"{ToolsRoute}/{id}", input);
    }

    // DELETE sends back no body (204), so there's no data to hand back, just yes or no
    public Task<ApiResult<bool>> DeleteAsync(int id)
    {
        return SendAsync<bool>(HttpMethod.Delete, $"{ToolsRoute}/{id}", null);
    }

    /* ---------- the one method that actually does the work ---------- */

    /// <summary>
    /// Sends the request, reads the answer, logs it, and never throws at the page.
    /// </summary>
    private async Task<ApiResult<TData>> SendAsync<TData>(HttpMethod method, string route, object? body)
    {
        string logRoute = "/" + route;

        using HttpRequestMessage request = new HttpRequestMessage(method, route);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        try
        {
            using HttpResponseMessage response = await httpClient.SendAsync(request);
            int statusCode = (int)response.StatusCode;
            string statusLine = $"{statusCode} {response.ReasonPhrase}";

            if (!response.IsSuccessStatusCode)
            {
                string errorMessage = await ReadErrorMessageAsync(response);
                requestLog.Add(method.Method, logRoute, statusLine, false);
                return ApiResult<TData>.Failure(statusCode, errorMessage);
            }

            requestLog.Add(method.Method, logRoute, statusLine, true);

            // 204 No Content has nothing to read, it just means "done"
            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                return ApiResult<TData>.Success(statusCode, default);
            }

            TData? data = await response.Content.ReadFromJsonAsync<TData>();
            return ApiResult<TData>.Success(statusCode, data);
        }
        catch (HttpRequestException)
        {
            // the API isn't running, the port is wrong, or the network flaked
            requestLog.Add(method.Method, logRoute, "No response", false);
            return ApiResult<TData>.Failure(null, $"Couldn't reach the Shop Tools API at {httpClient.BaseAddress}. Is it running?");
        }
        catch (TaskCanceledException)
        {
            requestLog.Add(method.Method, logRoute, "Timed out", false);
            return ApiResult<TData>.Failure(null, "The Shop Tools API took too long to answer. Try again in a sec.");
        }
        catch (JsonException)
        {
            requestLog.Add(method.Method, logRoute, "Bad JSON", false);
            return ApiResult<TData>.Failure(null, "The API answered, but the data didn't look like tools.");
        }
    }

    /// <summary>
    /// Pulls a readable message out of the API's error body, falling back to the status code.
    /// </summary>
    private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
    {
        int statusCode = (int)response.StatusCode;
        string fallbackMessage = $"The API said no ({statusCode} {response.ReasonPhrase}).";

        try
        {
            ApiProblem? problem = await response.Content.ReadFromJsonAsync<ApiProblem>();
            if (problem is null)
            {
                return fallbackMessage;
            }

            // validation errors come back per field, so glue them into one readable line
            if (problem.Errors is not null && problem.Errors.Count > 0)
            {
                IEnumerable<string> fieldMessages = problem.Errors.SelectMany(fieldError => fieldError.Value);
                return $"{problem.Title} {string.Join(" ", fieldMessages)}";
            }

            string problemText = string.Join(" ", new[] { problem.Title, problem.Detail }.Where(text => !string.IsNullOrWhiteSpace(text)));
            return string.IsNullOrWhiteSpace(problemText) ? fallbackMessage : $"{problemText} ({statusCode})";
        }
        catch (Exception exception) when (exception is JsonException || exception is NotSupportedException)
        {
            // no JSON body (or not the shape we expected), the status code will have to do
            return fallbackMessage;
        }
    }

    /// <summary>
    /// The error body shape the API sends (standard "problem details" JSON).
    /// </summary>
    private class ApiProblem
    {
        public string? Title { get; set; }

        public string? Detail { get; set; }

        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
