using Kode.Application.Common.Interfaces;
using Kode.Application.Common.Models;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Cart.Commands.AddToCart;

public class AddToCartCommandHandler : IRequestHandler<AddToCartCommand, Result>
{
    private readonly IRepository<CartItem> _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public AddToCartCommandHandler(
        IRepository<CartItem> cartRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuario no autenticado");

        // Verify product exists and is active (with variants loaded)
        var product = await _productRepository.GetByIdWithDetailsAsync(request.ProductId, cancellationToken);
        if (product == null || !product.IsActive)
        {
            return Result.Failure("Producto no encontrado");
        }

        // Verify variant exists and has stock
        var variant = product.Variants.FirstOrDefault(v => v.Size == request.Size);
        if (variant == null)
        {
            return Result.Failure("Talla no disponible");
        }

        if (variant.Stock < request.Quantity)
        {
            return Result.Failure($"Stock insuficiente. Disponible: {variant.Stock}");
        }

        // Check if item already exists in cart
        var existingItem = await _cartRepository.FirstOrDefaultAsync(
            ci => ci.UserId == userId && ci.ProductId == request.ProductId && ci.Size == request.Size,
            cancellationToken);

        if (existingItem != null)
        {
            // Update quantity
            var newQuantity = existingItem.Quantity + request.Quantity;
            if (newQuantity > variant.Stock)
            {
                return Result.Failure($"Stock insuficiente. Máximo disponible: {variant.Stock}");
            }
            if (newQuantity > 10)
            {
                return Result.Failure("Máximo 10 unidades por producto");
            }
            existingItem.Quantity = newQuantity;
            _cartRepository.Update(existingItem);
        }
        else
        {
            // Add new item
            var cartItem = new CartItem
            {
                UserId = userId,
                ProductId = request.ProductId,
                Size = request.Size,
                Quantity = request.Quantity
            };
            await _cartRepository.AddAsync(cartItem, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
