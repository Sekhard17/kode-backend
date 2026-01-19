using Kode.Domain.Common;

namespace Kode.Domain.Entities;

public class WishlistItem : BaseEntity
{
    // Foreign keys
    public Guid UserId { get; set; }
    public Guid ProductId { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}
