using System.Diagnostics;
using MaisonLuxe.Web.Data;
using MaisonLuxe.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaisonLuxe.Web.Controllers;

public class HomeController : Controller
{
    private readonly MaisonLuxeDbContext _db;

    public HomeController(MaisonLuxeDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var featured = await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsFeatured)
            .OrderByDescending(p => p.Id)
            .Take(6)
            .ToListAsync(ct);
        return View(featured);
    }

    public IActionResult About() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
