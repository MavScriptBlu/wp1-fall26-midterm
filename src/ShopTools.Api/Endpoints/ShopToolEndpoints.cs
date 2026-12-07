using ShopTools.Api.Data;
using ShopTools.Api.Models;
using ShopTools.Api.Validation;

namespace ShopTools.Api.Endpoints;

/* ==========================================================
   SHOP TOOL ENDPOINTS
   All five routes live here:
     GET    /api/tools        list every tool
     GET    /api/tools/{id}   grab one tool
     POST   /api/tools        make a new tool
     PUT    /api/tools/{id}   replace a tool
     DELETE /api/tools/{id}   toss a tool
   ========================================================== */

/// <summary>
/// Wires the tool routes onto the app. Program.cs just calls MapShopToolEndpoints().
/// </summary>
public static class ShopToolEndpoints
{
    public static IEndpointRouteBuilder MapShopToolEndpoints(this IEndpointRouteBuilder routes)
    {
        RouteGroupBuilder toolRoutes = routes.MapGroup("/api/tools");

        toolRoutes.MapGet("/", GetAllTools);
        toolRoutes.MapGet("/{id:int}", GetToolById);
        toolRoutes.MapPost("/", CreateTool);
        toolRoutes.MapPut("/{id:int}", UpdateTool);
        toolRoutes.MapDelete("/{id:int}", DeleteTool);

        return routes;
    }

    /* ---------- GET (retrieve) ---------- */

    /// <summary>
    /// 200 with every tool. An empty list is still a 200, the app shows its empty state for that.
    /// </summary>
    private static async Task<IResult> GetAllTools(IShopToolRepository repository)
    {
        IReadOnlyList<ShopTool> tools = await repository.GetAllAsync();
        return Results.Ok(tools);
    }

    /// <summary>
    /// 200 with the tool, or 404 if that id doesn't exist.
    /// </summary>
    private static async Task<IResult> GetToolById(int id, IShopToolRepository repository)
    {
        ShopTool? tool = await repository.GetByIdAsync(id);
        return tool is null ? ToolNotFound(id) : Results.Ok(tool);
    }

    /* ---------- POST (create) ---------- */

    /// <summary>
    /// 201 with the new tool and a Location header, or 400 with what was wrong.
    /// </summary>
    private static async Task<IResult> CreateTool(ShopToolInput? input, IShopToolRepository repository)
    {
        Dictionary<string, string[]> errors = ShopToolValidator.Validate(input);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors, title: "That tool didn't pass the checks.");
        }

        ShopTool created = await repository.CreateAsync(input!);
        return Results.Created($"/api/tools/{created.Id}", created);
    }

    /* ---------- PUT (update) ---------- */

    /// <summary>
    /// 200 with the updated tool, 400 if the input is bad, or 404 if the id doesn't exist.
    /// </summary>
    private static async Task<IResult> UpdateTool(int id, ShopToolInput? input, IShopToolRepository repository)
    {
        Dictionary<string, string[]> errors = ShopToolValidator.Validate(input);
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors, title: "That tool didn't pass the checks.");
        }

        ShopTool? updated = await repository.UpdateAsync(id, input!);
        return updated is null ? ToolNotFound(id) : Results.Ok(updated);
    }

    /* ---------- DELETE (remove) ---------- */

    /// <summary>
    /// 204 when it's gone, or 404 if it was never there.
    /// </summary>
    private static async Task<IResult> DeleteTool(int id, IShopToolRepository repository)
    {
        bool wasDeleted = await repository.DeleteAsync(id);
        return wasDeleted ? Results.NoContent() : ToolNotFound(id);
    }

    // one 404 shape for every route, so the app can show the same message everywhere
    private static IResult ToolNotFound(int id)
    {
        return Results.Problem(
            title: "Tool not found",
            detail: $"There's no tool with id {id}.",
            statusCode: StatusCodes.Status404NotFound);
    }
}
