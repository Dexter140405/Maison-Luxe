namespace MaisonLuxe.Web.Models;

public class Order
{
    public int Id { get; set; }
    public string OrderCode { get; set; } = "";
    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public DateTime PlacedAtUtc { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "Chờ xác nhận";
    public string ShippingName { get; set; } = "";
    public string ShippingPhone { get; set; } = "";
    public string ShippingAddress { get; set; } = "";
    public ICollection<OrderLine> Lines { get; set; } = new List<OrderLine>();
}
