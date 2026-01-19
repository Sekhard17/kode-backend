using Kode.Application.Common.Interfaces;
using Kode.Application.Features.Cart.DTOs;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Cart.Queries.GetCart;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, CartDto>
{
    private readonly ICartRepository _cartRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetCartQueryHandler(
        ICartRepository cartRepository,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _currentUserService = currentUserService;
    }

    public async Task<CartDto> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuario no autenticado");

        var cartItems = await _cartRepository.GetUserCartAsync(userId, cancellationToken);

        var items = cartItems.Select(ci =>
        {
            var variant = ci.Product.Variants.FirstOrDefault(v => v.Size == ci.Size);
            var primaryImage = ci.Product.Images.FirstOrDefault(i => i.IsPrimary)?.Url
                               ?? ci.Product.Images.FirstOrDefault()?.Url;

            return new CartItemDto(
                ci.Id,
                ci.ProductId,
                ci.Product.Name,
                ci.Product.Slug,
                primaryImage,
                ci.Product.Price,
                ci.Size,
                ci.Quantity,
                ci.Product.Price * ci.Quantity,
                variant?.Stock >= ci.Quantity,
                variant?.Stock ?? 0
            );
        }).ToList();

        return new CartDto(
            items,
            items.Sum(i => i.TotalPrice),
            items.Sum(i => i.Quantity)
        );
    }
}
