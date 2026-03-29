using MaisonLuxe.Web.Infrastructure;
using MaisonLuxe.Web.Models.ViewModels;
using MaisonLuxe.Web.Patterns.Facade;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaisonLuxe.Web.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly CheckoutFacade _checkout;

    public CheckoutController(CheckoutFacade checkout)
    {
        _checkout = checkout;
    }

    public IActionResult Index()
    {
        var cart = SessionCart.GetCart(HttpContext.Session);
        if (cart.Count == 0)
            return RedirectToAction("Index", "Cart");
        return View(new CheckoutViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model, CancellationToken ct)
    {
        var cart = SessionCart.GetCart(HttpContext.Session);
        if (!ModelState.IsValid || cart.Count == 0)
            return View(model);

        var userId = User.GetUserId();
        if (userId == null) return Challenge();

        var result = await _checkout.PlaceOrderAsync(
            userId.Value,
            model.ShippingName,
            model.ShippingPhone,
            model.ShippingAddress,
            cart,
            ct);

        if (!result.Success)
        {
            ModelState.AddModelError("", result.Message);
            return View(model);
        }

        SessionCart.Clear(HttpContext.Session);
        TempData["OrderCode"] = result.Order?.OrderCode;
        return RedirectToAction(nameof(Success));
    }

    public IActionResult Success()
    {
        ViewBag.OrderCode = TempData["OrderCode"];
        return View();
    }
}
