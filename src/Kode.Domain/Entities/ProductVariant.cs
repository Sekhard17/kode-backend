using Kode.Domain.Common;
using Kode.Domain.Enums;

namespace Kode.Domain.Entities;

public class ProductVariant : BaseEntity
{
    public Size Size { get; set; }
    public int Stock { get; set; } = 0;
    public string? Sku { get; set; } // Stock Keeping Unit

    // Foreign keys
    public Guid ProductId { get; set; }

    // Navigation properties
    public virtual Product Product { get; set; } = null!;

    public bool IsAvailable => Stock > 0;
}
