using Kode.Domain.Common;

namespace Kode.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; } // Precio anterior para mostrar descuento
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; } = false;

    // Foreign keys
    public Guid CategoryId { get; set; }

    // Navigation properties
    public virtual Category Category { get; set; } = null!;
    public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public virtual ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();

    public bool HasDiscount => CompareAtPrice.HasValue && CompareAtPrice > Price;
    public decimal? DiscountPercentage => HasDiscount
        ? Math.Round((1 - (Price / CompareAtPrice!.Value)) * 100)
        : null;
}
