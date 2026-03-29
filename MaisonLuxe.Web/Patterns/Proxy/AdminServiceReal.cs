using MaisonLuxe.Web.Data;
using MaisonLuxe.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MaisonLuxe.Web.Patterns.Proxy;

public class AdminServiceReal : IAdminService
{
    private readonly MaisonLuxeDbContext _db;

    public AdminServiceReal(MaisonLuxeDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<AppUser>> GetCustomersAsync(CancellationToken ct = default)
    {
        return await _db.Users.AsNoTracking()
            .Where(u => !u.IsAdmin)
            .OrderBy(u => u.Email)
            .ToListAsync(ct);
    }

    public async Task DeleteCustomerAsync(int userId, CancellationToken ct = default)
    {
        if (await _db.Orders.AnyAsync(o => o.UserId == userId, ct))
            return;
        var wishes = await _db.WishlistItems.Where(w => w.UserId == userId).ToListAsync(ct);
        _db.WishlistItems.RemoveRange(wishes);
        var u = await _db.Users.FirstOrDefaultAsync(x => x.Id == userId && !x.IsAdmin, ct);
        if (u == null) return;
        _db.Users.Remove(u);
        await _db.SaveChangesAsync(ct);
    }

    public string GetSecretDashboardNote() =>
        "";
}
