using MaisonLuxe.Web.Data;
using MaisonLuxe.Web.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaisonLuxe.Web.Controllers;

[Authorize]
public class WishlistController : Controller
{
    private readonly MaisonLuxeDbContext _db;

    public WishlistController(MaisonLuxeDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var id = User.GetUserId();
        if (id == null) return Challenge();
        var ids = await WishlistHelper.GetProductIdsAsync(_db, id.Value, ct);
        var products = await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => ids.Contains(p.Id))
            .ToListAsync(ct);
        return View(products);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id, CancellationToken ct)
    {
        var uid = User.GetUserId();
        if (uid == null) return Challenge();
        await WishlistHelper.ToggleAsync(_db, uid.Value, id, ct);
        var referer = Request.Headers.Referer.ToString();
        if (Uri.TryCreate(referer, UriKind.Absolute, out var u) &&
            string.Equals(u.Host, Request.Host.Host, StringComparison.OrdinalIgnoreCase))
            return Redirect(referer);
        return RedirectToAction(nameof(Index));
    }
}
