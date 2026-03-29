using MaisonLuxe.Web.Data;
using MaisonLuxe.Web.Infrastructure;
using MaisonLuxe.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaisonLuxe.Web.Controllers;

public class CartController : Controller
{
    private readonly MaisonLuxeDbContext _db;

    public CartController(MaisonLuxeDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var lines = SessionCart.GetCart(HttpContext.Session);
        var items = new List<CartItemVm>();
        foreach (var l in lines)
        {
            var p = await _db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == l.ProductId, ct);
            if (p != null) items.Add(new CartItemVm { Line = l, Product = p });
        }
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int id, int qty = 1, CancellationToken ct = default)
    {
        if (!await _db.Products.AnyAsync(p => p.Id == id, ct))
            return NotFound();
        SessionCart.Add(HttpContext.Session, id, qty);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(int id, int qty)
    {
        SessionCart.SetQty(HttpContext.Session, id, qty);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        SessionCart.SetQty(HttpContext.Session, id, 0);
        return RedirectToAction(nameof(Index));
    }
}
