using MaisonLuxe.Web.Data;
using MaisonLuxe.Web.Infrastructure;
using MaisonLuxe.Web.Models;
using MaisonLuxe.Web.Models.ViewModels;
using MaisonLuxe.Web.Patterns.Proxy;
using MaisonLuxe.Web.Patterns.TemplateMethod;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MaisonLuxe.Web.Controllers;

[Authorize(Policy = "AdminOnly")]
public class AdminController : Controller
{
    private readonly MaisonLuxeDbContext _db;

    public AdminController(MaisonLuxeDbContext db)
    {
        _db = db;
    }

    private IAdminService AdminService =>
        new AdminServiceProxy(new AdminServiceReal(_db), () => User.IsAdminUser());

    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        ViewBag.ProxyNote = AdminService.GetSecretDashboardNote();
        ViewBag.ReportHtml = await new OverviewReportGenerator().BuildHtmlReportAsync(_db, ct);
        return View();
    }

    public async Task<IActionResult> Revenue(CancellationToken ct)
    {
        ViewBag.ReportHtml = await new RevenueReportGenerator().BuildHtmlReportAsync(_db, ct);
        return View();
    }

    public async Task<IActionResult> Products(CancellationToken ct)
    {
        var list = await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .OrderByDescending(p => p.Id)
            .ToListAsync(ct);
        return View(list);
    }

    public async Task<IActionResult> ProductCreate(CancellationToken ct)
    {
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync(ct);
        return View(new ProductEditViewModel { CategoryId = (await _db.Categories.FirstAsync(ct)).Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProductCreate(ProductEditViewModel model, CancellationToken ct)
    {
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync(ct);
        if (!ModelState.IsValid) return View(model);

        model.Slug = string.IsNullOrWhiteSpace(model.Slug)
            ? "sp-" + Guid.NewGuid().ToString("N")[..8]
            : model.Slug.Trim().Replace(" ", "-").ToLowerInvariant();

        _db.Products.Add(new Product
        {
            Name = model.Name,
            Slug = model.Slug,
            Description = model.Description ?? "",
            Price = model.Price,
            ImageUrl = model.ImageUrl ?? "",
            IsFeatured = model.IsFeatured,
            CategoryId = model.CategoryId
        });
        await _db.SaveChangesAsync(ct);
        TempData["Msg"] = "Đã thêm sản phẩm.";
        return RedirectToAction(nameof(Products));
    }

    public async Task<IActionResult> ProductEdit(int id, CancellationToken ct)
    {
        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p == null) return NotFound();
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync(ct);
        return View(new ProductEditViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Slug = p.Slug,
            Description = p.Description,
            Price = p.Price,
            ImageUrl = p.ImageUrl,
            IsFeatured = p.IsFeatured,
            CategoryId = p.CategoryId
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProductEdit(ProductEditViewModel model, CancellationToken ct)
    {
        ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync(ct);
        if (!ModelState.IsValid) return View(model);

        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == model.Id, ct);
        if (p == null) return NotFound();

        p.Name = model.Name;
        p.Slug = string.IsNullOrWhiteSpace(model.Slug) ? p.Slug : model.Slug.Trim().Replace(" ", "-").ToLowerInvariant();
        p.Description = model.Description ?? "";
        p.Price = model.Price;
        p.ImageUrl = model.ImageUrl ?? "";
        p.IsFeatured = model.IsFeatured;
        p.CategoryId = model.CategoryId;
        await _db.SaveChangesAsync(ct);
        TempData["Msg"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProductDelete(int id, CancellationToken ct)
    {
        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p != null)
        {
            _db.Products.Remove(p);
            try
            {
                await _db.SaveChangesAsync(ct);
                TempData["Msg"] = "Đã xóa sản phẩm.";
            }
            catch
            {
                TempData["Error"] = "Không thể xóa (có thể đang được tham chiếu bởi đơn hàng).";
            }
        }
        return RedirectToAction(nameof(Products));
    }

    /// <summary>Prototype pattern: nhân bản sản phẩm.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProductDuplicate(int id, CancellationToken ct)
    {
        var orig = await _db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (orig == null) return NotFound();
        var copy = orig.CloneForNewEntity();
        _db.Products.Add(copy);
        await _db.SaveChangesAsync(ct);
        TempData["Msg"] = "Đã nhân bản sản phẩm (Prototype).";
        return RedirectToAction(nameof(Products));
    }

    public async Task<IActionResult> Orders(CancellationToken ct)
    {
        var list = await _db.Orders.AsNoTracking()
            .Include(o => o.Lines)
            .Include(o => o.User)
            .OrderByDescending(o => o.PlacedAtUtc)
            .ToListAsync(ct);
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OrderStatus(int id, string status, CancellationToken ct)
    {
        var o = await _db.Orders.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (o != null)
        {
            o.Status = status;
            await _db.SaveChangesAsync(ct);
            TempData["Msg"] = "Đã cập nhật trạng thái đơn.";
        }
        return RedirectToAction(nameof(Orders));
    }

    public async Task<IActionResult> Accounts(CancellationToken ct)
    {
        var users = await AdminService.GetCustomersAsync(ct);
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AccountDelete(int id, CancellationToken ct)
    {
        try
        {
            await AdminService.DeleteCustomerAsync(id, ct);
            TempData["Msg"] = "Đã xóa tài khoản khách (nếu không có đơn hàng).";
        }
        catch (UnauthorizedAccessException)
        {
            TempData["Error"] = "Không thể thực hiện.";
        }
        return RedirectToAction(nameof(Accounts));
    }
}
