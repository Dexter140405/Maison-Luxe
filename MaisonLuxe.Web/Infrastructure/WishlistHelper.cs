using MaisonLuxe.Web.Data;
using MaisonLuxe.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MaisonLuxe.Web.Infrastructure;

public static class WishlistHelper
{
    public static async Task<List<int>> GetProductIdsAsync(MaisonLuxeDbContext db, int userId, CancellationToken ct = default)
    {
        return await db.WishlistItems.AsNoTracking()
            .Where(w => w.UserId == userId)
            .Select(w => w.ProductId)
            .ToListAsync(ct);
    }

    public static async Task ToggleAsync(MaisonLuxeDbContext db, int userId, int productId, CancellationToken ct = default)
    {
        var existing = await db.WishlistItems.FirstOrDefaultAsync(
            w => w.UserId == userId && w.ProductId == productId, ct);
        if (existing != null)
        {
            db.WishlistItems.Remove(existing);
        }
        else
        {
            db.WishlistItems.Add(new WishlistItem { UserId = userId, ProductId = productId });
        }
        await db.SaveChangesAsync(ct);
    }
}
