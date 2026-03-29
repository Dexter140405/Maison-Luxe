using System.Text.Json;
using MaisonLuxe.Web.Patterns.Facade;

namespace MaisonLuxe.Web.Infrastructure;

public static class SessionCart
{
    private const string Key = "MaisonCart";

    public static List<CartLine> GetCart(ISession session)
    {
        var json = session.GetString(Key);
        if (string.IsNullOrEmpty(json)) return new List<CartLine>();
        try
        {
            return JsonSerializer.Deserialize<List<CartLine>>(json) ?? new List<CartLine>();
        }
        catch
        {
            return new List<CartLine>();
        }
    }

    public static void SaveCart(ISession session, List<CartLine> lines)
    {
        session.SetString(Key, JsonSerializer.Serialize(lines));
    }

    public static void Add(ISession session, int productId, int qty)
    {
        var cart = GetCart(session);
        var line = cart.FirstOrDefault(x => x.ProductId == productId);
        if (line != null) line.Quantity += qty;
        else cart.Add(new CartLine { ProductId = productId, Quantity = qty });
        SaveCart(session, cart);
    }

    public static void SetQty(ISession session, int productId, int qty)
    {
        var cart = GetCart(session);
        cart.RemoveAll(x => x.ProductId == productId);
        if (qty > 0) cart.Add(new CartLine { ProductId = productId, Quantity = qty });
        SaveCart(session, cart);
    }

    public static void Clear(ISession session) => session.Remove(Key);
}
