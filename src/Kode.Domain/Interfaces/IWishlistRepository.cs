using Kode.Domain.Entities;

namespace Kode.Domain.Interfaces;

public interface IWishlistRepository : IRepository<WishlistItem>
{
    Task<IEnumerable<WishlistItem>> GetUserWishlistAsync(Guid userId, CancellationToken cancellationToken = default);
}
