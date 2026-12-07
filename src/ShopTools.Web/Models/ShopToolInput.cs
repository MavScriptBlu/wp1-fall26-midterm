using System.ComponentModel.DataAnnotations;

namespace ShopTools.Web.Models;

/* ==========================================================
   SHOP TOOL INPUT (app side)
   What the form fills in and what gets sent on POST and PUT.
   The form checks the basics first, the API still has the
   final say.
   ========================================================== */

/// <summary>
/// The form model for adding or editing a tool.
/// </summary>
public class ShopToolInput
{
    [Required(ErrorMessage = "Give the tool a name.")]
    [StringLength(80)]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Pick a category.")]
    [StringLength(40)]
    public string? Category { get; set; }

    [Range(0, 9999, ErrorMessage = "Quantity has to be between 0 and 9999.")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Where does it live?")]
    [StringLength(60)]
    public string? Location { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

    /// <summary>
    /// Fills the form from an existing tool, used when you hit Edit.
    /// </summary>
    public static ShopToolInput FromTool(ShopTool tool)
    {
        return new ShopToolInput
        {
            Name = tool.Name,
            Category = tool.Category,
            Quantity = tool.Quantity,
            Location = tool.Location,
            Notes = tool.Notes
        };
    }
}
