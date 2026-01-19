using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Kode.Infrastructure.Persistence.Repositories;

public class CartRepository : Repository<CartItem>, ICartRepository
{
    public CartRepository(KodeDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<CartItem>> GetUserCartAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(ci => ci.UserId == userId)
            .Include(ci => ci.Product)
                .ThenInclude(p => p.Images)
            .Include(ci => ci.Product)
                .ThenInclude(p => p.Variants)
            .ToListAsync(cancellationToken);
    }
}
