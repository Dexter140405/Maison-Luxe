using MaisonLuxe.Web.Patterns.Facade;

namespace MaisonLuxe.Web.Models.ViewModels;

public class CartItemVm
{
    public CartLine Line { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
