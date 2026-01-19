using Kode.Application.Common.Interfaces;
using Kode.Application.Common.Models;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Wishlist.Commands.AddToWishlist;

public class AddToWishlistCommandHandler : IRequestHandler<AddToWishlistCommand, Result>
{
    private readonly IRepository<WishlistItem> _wishlistRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public AddToWishlistCommandHandler(
        IRepository<WishlistItem> wishlistRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _wishlistRepository = wishlistRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(AddToWishlistCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuario no autenticado");

        // Verify product exists
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null || !product.IsActive)
        {
            return Result.Failure("Producto no encontrado");
        }

        // Check if already in wishlist
        var existing = await _wishlistRepository.FirstOrDefaultAsync(
            w => w.UserId == userId && w.ProductId == request.ProductId,
            cancellationToken);

        if (existing != null)
        {
            return Result.Failure("El producto ya está en tu lista de deseos");
        }

        var wishlistItem = new WishlistItem
        {
            UserId = userId,
            ProductId = request.ProductId
        };

        await _wishlistRepository.AddAsync(wishlistItem, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
