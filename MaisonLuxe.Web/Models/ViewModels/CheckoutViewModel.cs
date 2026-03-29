using System.ComponentModel.DataAnnotations;

namespace MaisonLuxe.Web.Models.ViewModels;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Nhập họ tên người nhận.")]
    [Display(Name = "Họ tên người nhận")]
    public string ShippingName { get; set; } = "";

    [Required(ErrorMessage = "Nhập số điện thoại.")]
    [Display(Name = "Điện thoại")]
    public string ShippingPhone { get; set; } = "";

    [Required(ErrorMessage = "Nhập địa chỉ giao hàng.")]
    [Display(Name = "Địa chỉ giao hàng")]
    public string ShippingAddress { get; set; } = "";
}
