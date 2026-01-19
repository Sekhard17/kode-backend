using Kode.Application.Common.Interfaces;
using Kode.Application.Features.Wishlist.DTOs;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Wishlist.Queries.GetWishlist;

public class GetWishlistQueryHandler : IRequestHandler<GetWishlistQuery, WishlistDto>
{
    private readonly IWishlistRepository _wishlistRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetWishlistQueryHandler(
        IWishlistRepository wishlistRepository,
        ICurrentUserService currentUserService)
    {
        _wishlistRepository = wishlistRepository;
        _currentUserService = currentUserService;
    }

    public async Task<WishlistDto> Handle(GetWishlistQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuario no autenticado");

        var wishlistItems = await _wishlistRepository.GetUserWishlistAsync(userId, cancellationToken);

        var items = wishlistItems.Select(w =>
        {
            var primaryImage = w.Product.Images.FirstOrDefault(i => i.IsPrimary)?.Url
                               ?? w.Product.Images.FirstOrDefault()?.Url;
            var isAvailable = w.Product.Variants.Any(v => v.Stock > 0);

            return new WishlistItemDto(
                w.Id,
                w.ProductId,
                w.Product.Name,
                w.Product.Slug,
                primaryImage,
                w.Product.Price,
                w.Product.CompareAtPrice,
                w.Product.HasDiscount,
                isAvailable,
                w.CreatedAt
            );
        }).ToList();

        return new WishlistDto(items, items.Count);
    }
}
