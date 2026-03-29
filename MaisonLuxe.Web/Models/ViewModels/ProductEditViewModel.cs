using System.ComponentModel.DataAnnotations;

namespace MaisonLuxe.Web.Models.ViewModels;

public class ProductEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nhập tên sản phẩm.")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = "";

    [Display(Name = "Slug (URL)")]
    public string Slug { get; set; } = "";

    [Display(Name = "Mô tả")]
    public string Description { get; set; } = "";

    [Range(0, double.MaxValue, ErrorMessage = "Giá không hợp lệ.")]
    [Display(Name = "Giá (₫)")]
    public decimal Price { get; set; }

    [Display(Name = "Ảnh (URL)")]
    public string ImageUrl { get; set; } = "";

    [Display(Name = "Nổi bật trang chủ")]
    public bool IsFeatured { get; set; }

    [Required]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }
}
