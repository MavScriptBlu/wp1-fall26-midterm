namespace ShopTools.Api.Models;

/* ==========================================================
   SHOP TOOL
   One tool sitting in the tool crib. This is the "resource"
   the whole API is built around.
   ========================================================== */

/// <summary>
/// A single tool in the shop's tool crib, with where it lives and how many we have.
/// </summary>
public class ShopTool
{
    // the API hands these out, nobody gets to pick their own id
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // stuff like "Measuring", "Cutting", "Hand Tools"
    public string Category { get; set; } = string.Empty;

    public int Quantity { get; set; }

    // which drawer, cart or shelf it's supposed to be in (spoiler: it never is)
    public string Location { get; set; } = string.Empty;

    // optional, so this one is allowed to be empty
    public string? Notes { get; set; }

    // stamped every time a tool is made or changed, so PUT has proof it worked
    public DateTime UpdatedAtUtc { get; set; }
}
