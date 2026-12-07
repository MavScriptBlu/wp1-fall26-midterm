using System.Net;
using System.Text;
using ShopTools.Web.Models;
using ShopTools.Web.Services;

namespace ShopTools.Tests;

/* ==========================================================
   SHOP TOOL API CLIENT TESTS
   Checks the app side: does the client turn every kind of
   answer (good data, empty list, 404, 400, API down) into
   something the page can show?
   ========================================================== */

/// <summary>
/// Tests for the consumer app's API client, using a fake handler instead of a real network.
/// </summary>
public class ShopToolApiClientTests
{
    /// <summary>
    /// A stand-in for the network that hands back whatever the test tells it to.
    /// </summary>
    private class FakeHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> respond;

        public FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> respond)
        {
            this.respond = respond;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(respond(request));
        }
    }

    private static ShopToolApiClient CreateClient(Func<HttpRequestMessage, HttpResponseMessage> respond, RequestLog requestLog)
    {
        HttpClient httpClient = new HttpClient(new FakeHandler(respond)) { BaseAddress = new Uri("http://localhost:5080/") };
        return new ShopToolApiClient(httpClient, requestLog);
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string json)
    {
        return new HttpResponseMessage(statusCode) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
    }

    [Fact]
    public async Task GetAll_GoodAnswer_ReturnsToolsAndLogsTheCall()
    {
        RequestLog requestLog = new RequestLog();
        ShopToolApiClient client = CreateClient(request => JsonResponse(HttpStatusCode.OK, "[{\"id\":1,\"name\":\"Caliper\",\"category\":\"Measuring\",\"quantity\":2,\"location\":\"Drawer 1\"}]"), requestLog);

        ApiResult<List<ShopTool>> result = await client.GetAllAsync();

        Assert.True(result.IsSuccess);
        Assert.Single(result.Data!);
        Assert.Equal("GET", requestLog.Entries[0].Method);
        Assert.Equal("/api/tools", requestLog.Entries[0].Route);
    }

    [Fact]
    public async Task GetAll_EmptyList_IsStillASuccess()
    {
        ShopToolApiClient client = CreateClient(request => JsonResponse(HttpStatusCode.OK, "[]"), new RequestLog());

        ApiResult<List<ShopTool>> result = await client.GetAllAsync();

        // success with zero tools is what flips the page into its empty state
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Data!);
    }

    [Fact]
    public async Task GetById_NotFound_GivesTheApisMessage()
    {
        ShopToolApiClient client = CreateClient(request => JsonResponse(HttpStatusCode.NotFound, "{\"title\":\"Tool not found\",\"detail\":\"There's no tool with id 9.\",\"status\":404}"), new RequestLog());

        ApiResult<ShopTool> result = await client.GetByIdAsync(9);

        Assert.False(result.IsSuccess);
        Assert.Equal(404, result.StatusCode);
        Assert.Contains("There's no tool with id 9.", result.ErrorMessage);
    }

    [Fact]
    public async Task Create_ValidationProblem_ListsTheFieldErrors()
    {
        ShopToolApiClient client = CreateClient(request => JsonResponse(HttpStatusCode.BadRequest, "{\"title\":\"That tool didn't pass the checks.\",\"status\":400,\"errors\":{\"name\":[\"The name is required.\"]}}"), new RequestLog());

        ApiResult<ShopTool> result = await client.CreateAsync(new ShopToolInput());

        Assert.False(result.IsSuccess);
        Assert.Equal(400, result.StatusCode);
        Assert.Contains("The name is required.", result.ErrorMessage);
    }

    [Fact]
    public async Task Delete_NoContent_IsASuccess()
    {
        RequestLog requestLog = new RequestLog();
        ShopToolApiClient client = CreateClient(request => new HttpResponseMessage(HttpStatusCode.NoContent), requestLog);

        ApiResult<bool> result = await client.DeleteAsync(3);

        Assert.True(result.IsSuccess);
        Assert.Equal(204, result.StatusCode);
        Assert.Equal("DELETE", requestLog.Entries[0].Method);
    }

    [Fact]
    public async Task AnyCall_ApiDown_GivesAFriendlyMessageInsteadOfCrashing()
    {
        RequestLog requestLog = new RequestLog();
        ShopToolApiClient client = CreateClient(request => throw new HttpRequestException("Connection refused"), requestLog);

        ApiResult<List<ShopTool>> result = await client.GetAllAsync();

        Assert.False(result.IsSuccess);
        Assert.Null(result.StatusCode);
        Assert.Contains("Couldn't reach the Shop Tools API", result.ErrorMessage);
        Assert.Equal("No response", requestLog.Entries[0].Outcome);
    }
}
