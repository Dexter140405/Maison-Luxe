using MaisonLuxe.Web.Data;
using MaisonLuxe.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace MaisonLuxe.Web.Patterns.Facade;

public class CheckoutResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public Order? Order { get; set; }
}

/// <summary>
/// Facade: gom các bước kiểm tra giỏ, tính tiền, tạo đơn, lưu SQL.
/// </summary>
public class CheckoutFacade
{
    private readonly MaisonLuxeDbContext _db;

    public CheckoutFacade(MaisonLuxeDbContext db)
    {
        _db = db;
    }

    public async Task<CheckoutResult> PlaceOrderAsync(
        int userId,
        string shippingName,
        string shippingPhone,
        string shippingAddress,
        IReadOnlyList<CartLine> cartLines,
        CancellationToken ct = default)
    {
        var result = new CheckoutResult();
        if (cartLines.Count == 0)
        {
            result.Message = "Giỏ hàng trống.";
            return result;
        }

        var lines = new List<OrderLine>();
        decimal total = 0;
        foreach (var cl in cartLines)
        {
            var p = await _db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == cl.ProductId, ct);
            if (p == null) continue;
            lines.Add(new OrderLine
            {
                ProductId = p.Id,
                ProductName = p.Name,
                UnitPrice = p.Price,
                Quantity = cl.Quantity
            });
            total += p.Price * cl.Quantity;
        }

        if (lines.Count == 0)
        {
            result.Message = "Không có sản phẩm hợp lệ trong giỏ.";
            return result;
        }

        var maxId = await _db.Orders.MaxAsync(o => (int?)o.Id, ct) ?? 0;
        var code = "ML-" + DateTime.UtcNow.ToString("yyyyMMdd") + "-" + (maxId + 1).ToString("D5");

        var order = new Order
        {
            OrderCode = code,
            UserId = userId,
            PlacedAtUtc = DateTime.UtcNow,
            Total = total,
            Status = "Chờ xác nhận",
            ShippingName = shippingName,
            ShippingPhone = shippingPhone,
            ShippingAddress = shippingAddress,
            Lines = lines
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(ct);

        result.Success = true;
        result.Order = order;
        result.Message = "Đặt hàng thành công.";
        return result;
    }
}

public class CartLine
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
