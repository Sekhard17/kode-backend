using Kode.Application.Common.Interfaces;
using Kode.Application.Common.Models;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Wishlist.Commands.RemoveFromWishlist;

public class RemoveFromWishlistCommandHandler : IRequestHandler<RemoveFromWishlistCommand, Result>
{
    private readonly IRepository<WishlistItem> _wishlistRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public RemoveFromWishlistCommandHandler(
        IRepository<WishlistItem> wishlistRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _wishlistRepository = wishlistRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(RemoveFromWishlistCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuario no autenticado");

        var wishlistItem = await _wishlistRepository.FirstOrDefaultAsync(
            w => w.UserId == userId && w.ProductId == request.ProductId,
            cancellationToken);

        if (wishlistItem == null)
        {
            return Result.Failure("Producto no encontrado en tu lista de deseos");
        }

        _wishlistRepository.Remove(wishlistItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
