namespace ShopTools.Web.Models;

/* ==========================================================
   SHOP TOOL (app side)
   The app's own copy of what the API sends back. The app
   never touches the API's code, it only knows the JSON.
   ========================================================== */

/// <summary>
/// One tool as the API returns it.
/// </summary>
public class ShopTool
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public string Location { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
