using MaisonLuxe.Web.Data;
using MaisonLuxe.Web.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaisonLuxe.Web.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly MaisonLuxeDbContext _db;

    public OrdersController(MaisonLuxeDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var id = User.GetUserId();
        if (id == null) return Challenge();
        var orders = await _db.Orders.AsNoTracking()
            .Include(o => o.Lines)
            .Where(o => o.UserId == id)
            .OrderByDescending(o => o.PlacedAtUtc)
            .ToListAsync(ct);
        return View(orders);
    }
}
