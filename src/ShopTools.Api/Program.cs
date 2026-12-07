using ShopTools.Api.Data;
using ShopTools.Api.Endpoints;

/* ==========================================================
   SHOP TOOLS API - startup
   Registers the repository, turns on nice error bodies, and
   maps the tool routes. Runs on http://localhost:5080.
   ========================================================== */

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// one shared in-memory repository for the whole app, so data survives between requests
builder.Services.AddSingleton<IShopToolRepository, InMemoryShopToolRepository>();

// gives every error a consistent JSON body (title + detail) the app can read
builder.Services.AddProblemDetails();

WebApplication app = builder.Build();

// crashes come back as a 500 problem body instead of an HTML stack trace
app.UseExceptionHandler();
app.UseStatusCodePages();

// a tiny "is it alive?" route, handy before hitting record on the demo
app.MapGet("/", () => Results.Ok(new { name = "Shop Tools API", status = "running", tools = "/api/tools" }));

app.MapShopToolEndpoints();

app.Run();

