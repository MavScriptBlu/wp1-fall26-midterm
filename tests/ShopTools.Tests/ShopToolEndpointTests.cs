using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using ShopTools.Api.Models;
using ApiEntryPoint = ShopTools.Api.Models.ShopTool;

namespace ShopTools.Tests;

/* ==========================================================
   SHOP TOOL ENDPOINT TESTS
   Spins the whole API up in memory and hits every route for
   real: GET, POST, PUT, DELETE, plus the 400 and 404 paths.
   ========================================================== */

/// <summary>
/// End to end checks for the /api/tools routes.
/// </summary>
public class ShopToolEndpointTests
{
    // a brand new API per test, so tests can't mess with each other's data
    // (any class from the API project works as the "which app?" marker, Program is taken by both apps)
    private static HttpClient CreateClient()
    {
        WebApplicationFactory<ApiEntryPoint> factory = new WebApplicationFactory<ApiEntryPoint>();
        return factory.CreateClient();
    }

    private static ShopToolInput GoodInput(string name)
    {
        return new ShopToolInput
        {
            Name = name,
            Category = "Measuring",
            Quantity = 3,
            Location = "Inspection bench, drawer 3",
            Notes = "Test tool"
        };
    }

    /* ---------- GET ---------- */

    [Fact]
    public async Task GetAll_ReturnsStarterTools()
    {
        HttpClient client = CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/tools");
        List<ShopTool>? tools = await response.Content.ReadFromJsonAsync<List<ShopTool>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(tools);
        Assert.Equal(4, tools.Count);
    }

    [Fact]
    public async Task GetById_UnknownId_Returns404()
    {
        HttpClient client = CreateClient();

        HttpResponseMessage response = await client.GetAsync("/api/tools/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /* ---------- POST ---------- */

    [Fact]
    public async Task Post_GoodTool_Returns201AndShowsUpInList()
    {
        HttpClient client = CreateClient();

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/tools", GoodInput("Dial Indicator"));
        ShopTool? created = await response.Content.ReadFromJsonAsync<ShopTool>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(created);
        Assert.Equal($"/api/tools/{created.Id}", response.Headers.Location?.ToString());

        ShopTool? fetched = await client.GetFromJsonAsync<ShopTool>($"/api/tools/{created.Id}");
        Assert.Equal("Dial Indicator", fetched?.Name);
    }

    [Fact]
    public async Task Post_BadTool_Returns400WithFieldErrors()
    {
        HttpClient client = CreateClient();
        ShopToolInput badInput = new ShopToolInput { Name = "", Category = "Measuring", Quantity = -1, Location = "" };

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/tools", badInput);
        string body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("name", body);
        Assert.Contains("quantity", body);
        Assert.Contains("location", body);
    }

    /* ---------- PUT ---------- */

    [Fact]
    public async Task Put_ExistingTool_ChangesIt()
    {
        HttpClient client = CreateClient();
        ShopToolInput changes = GoodInput("Digital Caliper (6 in)");
        changes.Quantity = 5;

        HttpResponseMessage response = await client.PutAsJsonAsync("/api/tools/1", changes);
        ShopTool? fetched = await client.GetFromJsonAsync<ShopTool>("/api/tools/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(5, fetched?.Quantity);
    }

    [Fact]
    public async Task Put_UnknownId_Returns404()
    {
        HttpClient client = CreateClient();

        HttpResponseMessage response = await client.PutAsJsonAsync("/api/tools/9999", GoodInput("Ghost Tool"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /* ---------- DELETE ---------- */

    [Fact]
    public async Task Delete_ExistingTool_RemovesIt()
    {
        HttpClient client = CreateClient();

        HttpResponseMessage response = await client.DeleteAsync("/api/tools/2");
        HttpResponseMessage lookup = await client.GetAsync("/api/tools/2");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, lookup.StatusCode);
    }

    [Fact]
    public async Task Delete_EveryTool_LeavesAnEmptyList()
    {
        HttpClient client = CreateClient();

        for (int toolId = 1; toolId <= 4; toolId++)
        {
            await client.DeleteAsync($"/api/tools/{toolId}");
        }

        List<ShopTool>? tools = await client.GetFromJsonAsync<List<ShopTool>>("/api/tools");

        // the app's empty state depends on this being a 200 with [] and not an error
        Assert.NotNull(tools);
        Assert.Empty(tools);
    }
}
