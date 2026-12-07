using ShopTools.Web.Components;
using ShopTools.Web.Services;

/* ==========================================================
   SHOP TOOLS APP - startup
   The consumer app. Runs on http://localhost:5090 and calls
   the API at whatever ShopToolsApi:BaseUrl says (default
   http://localhost:5080).
   ========================================================== */

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// one request log per browser session, so the on-screen log only shows your own calls
builder.Services.AddScoped<RequestLog>();

// the API address lives in appsettings.json so it's easy to change without touching code
string apiBaseUrl = builder.Configuration["ShopToolsApi:BaseUrl"] ?? "http://localhost:5080/";

builder.Services.AddHttpClient<ShopToolApiClient>(httpClient =>
{
    httpClient.BaseAddress = new Uri(apiBaseUrl.EndsWith('/') ? apiBaseUrl : apiBaseUrl + "/");
    // don't leave the page spinning forever if the API hangs
    httpClient.Timeout = TimeSpan.FromSeconds(10);
});

WebApplication app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
