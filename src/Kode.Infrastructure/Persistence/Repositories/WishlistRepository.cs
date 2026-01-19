using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Kode.Infrastructure.Persistence.Repositories;

public class WishlistRepository : Repository<WishlistItem>, IWishlistRepository
{
    public WishlistRepository(KodeDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<WishlistItem>> GetUserWishlistAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(w => w.UserId == userId)
            .Include(w => w.Product)
                .ThenInclude(p => p.Images)
            .Include(w => w.Product)
                .ThenInclude(p => p.Variants)
            .OrderByDescending(w => w.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
