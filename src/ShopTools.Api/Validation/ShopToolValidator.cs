using ShopTools.Api.Models;

namespace ShopTools.Api.Validation;

/* ==========================================================
   SHOP TOOL VALIDATOR
   Checks the input before it gets anywhere near the
   repository. Same rules for POST and PUT, so it lives here
   once instead of being copy pasted into both routes.
   ========================================================== */

/// <summary>
/// Checks a tool input and hands back every problem it finds, grouped by field.
/// </summary>
public static class ShopToolValidator
{
    public const int MaxNameLength = 80;
    public const int MaxCategoryLength = 40;
    public const int MaxLocationLength = 60;
    public const int MaxNotesLength = 300;
    public const int MaxQuantity = 9999;

    /// <summary>
    /// Returns an empty dictionary when the input is good to go.
    /// </summary>
    public static Dictionary<string, string[]> Validate(ShopToolInput? input)
    {
        Dictionary<string, string[]> errors = new Dictionary<string, string[]>();

        // no body at all? nothing else to check, bail early
        if (input is null)
        {
            errors["body"] = new[] { "Send a tool in the request body." };
            return errors;
        }

        CheckRequiredText(errors, "name", input.Name, MaxNameLength);
        CheckRequiredText(errors, "category", input.Category, MaxCategoryLength);
        CheckRequiredText(errors, "location", input.Location, MaxLocationLength);

        if (input.Quantity < 0 || input.Quantity > MaxQuantity)
        {
            errors["quantity"] = new[] { $"Quantity has to be between 0 and {MaxQuantity}." };
        }

        // notes are optional, we only care if somebody wrote a novel
        if (input.Notes is not null && input.Notes.Length > MaxNotesLength)
        {
            errors["notes"] = new[] { $"Notes can be {MaxNotesLength} characters at most." };
        }

        return errors;
    }

    /// <summary>
    /// Shared check for the text fields that can't be blank and can't be huge.
    /// </summary>
    private static void CheckRequiredText(Dictionary<string, string[]> errors, string fieldName, string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[fieldName] = new[] { $"The {fieldName} is required." };
        }
        else if (value.Trim().Length > maxLength)
        {
            errors[fieldName] = new[] { $"The {fieldName} can be {maxLength} characters at most." };
        }
    }
}
