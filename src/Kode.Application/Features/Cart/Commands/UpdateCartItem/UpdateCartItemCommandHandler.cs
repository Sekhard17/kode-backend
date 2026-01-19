using Kode.Application.Common.Interfaces;
using Kode.Application.Common.Models;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Cart.Commands.UpdateCartItem;

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, Result>
{
    private readonly IRepository<CartItem> _cartRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public UpdateCartItemCommandHandler(
        IRepository<CartItem> cartRepository,
        IRepository<Product> productRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuario no autenticado");

        var cartItem = await _cartRepository.GetByIdAsync(request.CartItemId, cancellationToken);
        if (cartItem == null || cartItem.UserId != userId)
        {
            return Result.Failure("Item no encontrado");
        }

        if (request.Quantity <= 0)
        {
            _cartRepository.Remove(cartItem);
        }
        else
        {
            // Verify stock
            var product = await _productRepository.GetByIdAsync(cartItem.ProductId, cancellationToken);
            var variant = product?.Variants.FirstOrDefault(v => v.Size == cartItem.Size);

            if (variant == null || variant.Stock < request.Quantity)
            {
                return Result.Failure($"Stock insuficiente. Disponible: {variant?.Stock ?? 0}");
            }

            if (request.Quantity > 10)
            {
                return Result.Failure("Máximo 10 unidades por producto");
            }

            cartItem.Quantity = request.Quantity;
            _cartRepository.Update(cartItem);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
