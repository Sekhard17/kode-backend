using Kode.Domain.Entities;

namespace Kode.Domain.Interfaces;

public interface ICartRepository : IRepository<CartItem>
{
    Task<IEnumerable<CartItem>> GetUserCartAsync(Guid userId, CancellationToken cancellationToken = default);
}
