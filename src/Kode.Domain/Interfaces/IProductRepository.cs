using Kode.Domain.Entities;

namespace Kode.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Product?> GetBySlugWithDetailsAsync(string slug, CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
}
