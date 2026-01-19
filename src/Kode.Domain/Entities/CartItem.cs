using Kode.Domain.Common;
using Kode.Domain.Enums;

namespace Kode.Domain.Entities;

public class CartItem : BaseEntity
{
    public Size Size { get; set; }
    public int Quantity { get; set; }

    // Foreign keys
    public Guid UserId { get; set; }
    public Guid ProductId { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}
