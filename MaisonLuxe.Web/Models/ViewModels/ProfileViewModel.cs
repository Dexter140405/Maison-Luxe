using System.ComponentModel.DataAnnotations;

namespace MaisonLuxe.Web.Models.ViewModels;

public class ProfileViewModel
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Họ tên")]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = "";

    [Display(Name = "Điện thoại")]
    public string? Phone { get; set; }

    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }
}
