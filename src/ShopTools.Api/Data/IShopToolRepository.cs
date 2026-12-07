using ShopTools.Api.Models;

namespace ShopTools.Api.Data;

/* ==========================================================
   SHOP TOOL REPOSITORY (the contract)
   The routes only ever talk to this interface. Swap the
   in-memory version for SQL Server, Postgres, whatever, and
   the routes never know the difference.
   ========================================================== */

/// <summary>
/// Everything the API needs to read and change tools, without caring where they're stored.
/// </summary>
public interface IShopToolRepository
{
    Task<IReadOnlyList<ShopTool>> GetAllAsync();

    // null means "no tool with that id"
    Task<ShopTool?> GetByIdAsync(int id);

    Task<ShopTool> CreateAsync(ShopToolInput input);

    // null means there was nothing to update
    Task<ShopTool?> UpdateAsync(int id, ShopToolInput input);

    // false means there was nothing to delete
    Task<bool> DeleteAsync(int id);
}
