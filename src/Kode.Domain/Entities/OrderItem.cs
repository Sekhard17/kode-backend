using Kode.Domain.Common;
using Kode.Domain.Enums;

namespace Kode.Domain.Entities;

public class OrderItem : BaseEntity
{
    public string ProductName { get; set; } = string.Empty; // Snapshot del nombre
    public decimal UnitPrice { get; set; } // Snapshot del precio
    public Size Size { get; set; }
    public int Quantity { get; set; }
    public string? ProductImageUrl { get; set; } // Snapshot de imagen

    // Foreign keys
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }

    // Navigation properties
    public virtual Order Order { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;

    public decimal TotalPrice => UnitPrice * Quantity;
}
