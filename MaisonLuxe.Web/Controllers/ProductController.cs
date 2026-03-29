using MaisonLuxe.Web.Data;
using MaisonLuxe.Web.Models;
using MaisonLuxe.Web.Patterns.Iterator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaisonLuxe.Web.Controllers;

public class ProductController : Controller
{
    private readonly MaisonLuxeDbContext _db;

    public ProductController(MaisonLuxeDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? category, CancellationToken ct)
    {
        var q = _db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();
        if (!string.IsNullOrEmpty(category))
            q = q.Where(p => p.Category!.Slug == category);

        var ordered = await q.OrderByDescending(p => p.Id).ToListAsync(ct);

        // Iterator pattern: duyệt danh mục qua custom iterator
        var catalog = new ProductCatalog(ordered);
        var list = new List<Product>();
        for (var it = catalog.GetIterator(); it.HasNext();)
        {
            var p = it.Next();
            if (p != null) list.Add(p);
        }

        ViewBag.Categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);
        ViewBag.ActiveCategory = category;
        return View(list);
    }

    public async Task<IActionResult> Details(string id, CancellationToken ct)
    {
        var p = await _db.Products.AsNoTracking()
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Slug == id, ct);
        if (p == null) return NotFound();
        return View(p);
    }
}
