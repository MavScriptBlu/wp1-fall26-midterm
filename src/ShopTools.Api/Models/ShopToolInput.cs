namespace ShopTools.Api.Models;

/* ==========================================================
   SHOP TOOL INPUT
   What a client sends on POST and PUT. No Id and no
   timestamp in here on purpose, the API owns those.
   ========================================================== */

/// <summary>
/// The body a client sends to create or update a tool.
/// </summary>
public class ShopToolInput
{
    public string? Name { get; set; }

    public string? Category { get; set; }

    public int Quantity { get; set; }

    public string? Location { get; set; }

    public string? Notes { get; set; }
}
