using System.ComponentModel.DataAnnotations;

namespace MaisonLuxe.Web.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Nhập email.")]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Nhập mật khẩu.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}
