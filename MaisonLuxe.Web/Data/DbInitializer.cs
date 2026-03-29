using MaisonLuxe.Web.Models;

namespace MaisonLuxe.Web.Data;

public static class DbInitializer
{
    public static void Seed(MaisonLuxeDbContext db)
    {
        if (db.Categories.Any()) return;

        var catNam = new Category { Name = "Đồ nam", Slug = "do-nam" };
        var catNu = new Category { Name = "Đồ nữ", Slug = "do-nu" };
        var catAo = new Category { Name = "Áo khoác", Slug = "ao-khoac" };
        var catPk = new Category { Name = "Phụ kiện", Slug = "phu-kien" };
        var catGiay = new Category { Name = "Giày dép", Slug = "giay-dep" };
        db.Categories.AddRange(catNam, catNu, catAo, catPk, catGiay);
        db.SaveChanges();

        db.Products.AddRange(
            new Product
            {
                Name = "Áo vest lụa midnight",
                Slug = "ao-vest-lua-midnight",
                Description = "Ve áo tròn cổ điển, lụa Italy. Đường may thủ công.",
                Price = 8_900_000,
                ImageUrl = "https://images.unsplash.com/photo-1594938298603-c8148c4dae35?w=600&q=80",
                IsFeatured = true,
                CategoryId = catNam.Id
            },
            new Product
            {
                Name = "Váy satin champagne",
                Slug = "vay-satin-champagne",
                Description = "Silhouette tối giản, satin cao cấp.",
                Price = 12_000_000,
                ImageUrl = "https://images.unsplash.com/photo-1595777457583-95e059d581b8?w=600&q=80",
                IsFeatured = true,
                CategoryId = catNu.Id
            },
            new Product
            {
                Name = "Trench coat nâu cognac",
                Slug = "trench-coat-cognac",
                Description = "Da thật Italia, lớp lót lông cừu có thể tháo rời.",
                Price = 14_900_000,
                ImageUrl = "https://images.unsplash.com/photo-1544022613-e87ca75a784a?w=600&q=80",
                IsFeatured = true,
                CategoryId = catAo.Id
            },
            new Product
            {
                Name = "Đồng hồ vàng hồng",
                Slug = "dong-ho-vang-hong",
                Description = "Mặt số enamel trắng, dây da cá sấu.",
                Price = 42_000_000,
                ImageUrl = "https://images.unsplash.com/photo-1524592094714-0f0654e20314?w=600&q=80",
                IsFeatured = false,
                CategoryId = catPk.Id
            },
            new Product
            {
                Name = "Khăn lụa Hermitage",
                Slug = "khan-lua-hermitage",
                Description = "Hoa văn baroque in tay, biên bo viền tỉ mỉ.",
                Price = 3_200_000,
                ImageUrl = "https://images.unsplash.com/photo-1583292650701-2b2744e83b84?w=600&q=80",
                IsFeatured = false,
                CategoryId = catPk.Id
            },
            new Product
            {
                Name = "Giày oxford da patina",
                Slug = "giay-oxford-patina",
                Description = "Patina thủ công, đế Goodyear.",
                Price = 11_500_000,
                ImageUrl = "https://images.unsplash.com/photo-1614252369475-4c1bb0a3fe49?w=600&q=80",
                IsFeatured = false,
                CategoryId = catGiay.Id
            });
        db.SaveChanges();

        db.Users.AddRange(
            new AppUser
            {
                Email = "admin@maisonluxe.vn",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                FullName = "Quản trị Maison Luxe",
                Phone = "0900 000 001",
                Address = "Lầu 8, Vincom Đồng Khởi",
                IsAdmin = true
            },
            new AppUser
            {
                Email = "khach@email.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
                FullName = "Khách hàng trải nghiệm",
                Phone = "0912 345 678",
                Address = "Quận 1, TP.HCM",
                IsAdmin = false
            });
        db.SaveChanges();
    }
}
