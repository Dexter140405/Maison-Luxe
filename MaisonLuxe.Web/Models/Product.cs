using MaisonLuxe.Web.Patterns.Prototype;

namespace MaisonLuxe.Web.Models;

public class Product : IProductPrototype
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = "";
    public bool IsFeatured { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public Product CloneForNewEntity()
    {
        return new Product
        {
            Id = 0,
            Name = Name + " (Bản sao)",
            Slug = Slug + "-copy-" + Guid.NewGuid().ToString("N")[..8],
            Description = Description,
            Price = Price,
            ImageUrl = ImageUrl,
            IsFeatured = false,
            CategoryId = CategoryId
        };
    }

    IProductPrototype IProductPrototype.Clone() => CloneForNewEntity();
}
