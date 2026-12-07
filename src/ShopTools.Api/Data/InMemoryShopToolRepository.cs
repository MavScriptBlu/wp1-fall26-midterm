using ShopTools.Api.Models;

namespace ShopTools.Api.Data;

/* ==========================================================
   IN-MEMORY SHOP TOOL REPOSITORY
   Keeps the tools in a plain list while the API is running.
   Restart the API and it goes back to the starter tools,
   which is honestly perfect for recording a demo.
   ========================================================== */

/// <summary>
/// A repository that keeps tools in memory. Quick, no database setup, resets on restart.
/// </summary>
public class InMemoryShopToolRepository : IShopToolRepository
{
    private readonly List<ShopTool> tools = new List<ShopTool>();

    // requests can land at the same time, so every read and write grabs this first
    private readonly object toolsLock = new object();

    private int nextId = 1;

    /// <summary>
    /// Loads a few starter tools so the list isn't empty the first time you open the app.
    /// </summary>
    public InMemoryShopToolRepository()
    {
        AddStarterTool("Digital Caliper (6 in)", "Measuring", 4, "Inspection bench, drawer 1", "Zero it before every check.");
        AddStarterTool("Outside Micrometer (0-1 in)", "Measuring", 2, "Inspection bench, drawer 2", null);
        AddStarterTool("Carbide End Mill (1/2 in)", "Cutting", 12, "Tool crib, bin C-14", "Check the flutes for chips before loading.");
        // the angle brackets in this one are on purpose, the app should show them as plain text
        AddStarterTool("Lathe Chuck Key", "Hand Tools", 1, "Lathe 2", "Never leave it in the chuck. <b>Never.</b>");
    }

    public Task<IReadOnlyList<ShopTool>> GetAllAsync()
    {
        lock (toolsLock)
        {
            // hand out copies so nobody outside can change the list behind our back
            List<ShopTool> copies = tools.Select(tool => CopyOf(tool)).ToList();
            return Task.FromResult<IReadOnlyList<ShopTool>>(copies);
        }
    }

    public Task<ShopTool?> GetByIdAsync(int id)
    {
        lock (toolsLock)
        {
            ShopTool? match = tools.FirstOrDefault(tool => tool.Id == id);
            return Task.FromResult(match is null ? null : CopyOf(match));
        }
    }

    public Task<ShopTool> CreateAsync(ShopToolInput input)
    {
        lock (toolsLock)
        {
            ShopTool created = BuildTool(nextId, input);
            nextId++;
            tools.Add(created);
            return Task.FromResult(CopyOf(created));
        }
    }

    public Task<ShopTool?> UpdateAsync(int id, ShopToolInput input)
    {
        lock (toolsLock)
        {
            int index = tools.FindIndex(tool => tool.Id == id);
            if (index < 0)
            {
                return Task.FromResult<ShopTool?>(null);
            }

            // PUT swaps the whole tool out, keeping only the id
            ShopTool updated = BuildTool(id, input);
            tools[index] = updated;
            return Task.FromResult<ShopTool?>(CopyOf(updated));
        }
    }

    public Task<bool> DeleteAsync(int id)
    {
        lock (toolsLock)
        {
            int removedCount = tools.RemoveAll(tool => tool.Id == id);
            return Task.FromResult(removedCount > 0);
        }
    }

    /// <summary>
    /// Turns client input into a real tool, trimming the junk whitespace off the text.
    /// </summary>
    private static ShopTool BuildTool(int id, ShopToolInput input)
    {
        string? trimmedNotes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim();

        return new ShopTool
        {
            Id = id,
            Name = (input.Name ?? string.Empty).Trim(),
            Category = (input.Category ?? string.Empty).Trim(),
            Quantity = input.Quantity,
            Location = (input.Location ?? string.Empty).Trim(),
            Notes = trimmedNotes,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    private static ShopTool CopyOf(ShopTool tool)
    {
        return new ShopTool
        {
            Id = tool.Id,
            Name = tool.Name,
            Category = tool.Category,
            Quantity = tool.Quantity,
            Location = tool.Location,
            Notes = tool.Notes,
            UpdatedAtUtc = tool.UpdatedAtUtc
        };
    }

    private void AddStarterTool(string name, string category, int quantity, string location, string? notes)
    {
        ShopToolInput starter = new ShopToolInput
        {
            Name = name,
            Category = category,
            Quantity = quantity,
            Location = location,
            Notes = notes
        };

        tools.Add(BuildTool(nextId, starter));
        nextId++;
    }
}
