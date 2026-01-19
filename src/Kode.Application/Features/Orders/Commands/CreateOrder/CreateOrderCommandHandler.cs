using Kode.Application.Common.Interfaces;
using Kode.Application.Common.Models;
using Kode.Application.Features.Orders.DTOs;
using Kode.Domain.Entities;
using Kode.Domain.Enums;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Result<OrderDto>>
{
    private readonly IRepository<Order> _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public CreateOrderCommandHandler(
        IRepository<Order> orderRepository,
        ICartRepository cartRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Result<OrderDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuario no autenticado");

        // Get cart items with product details
        var cartItems = (await _cartRepository.GetUserCartAsync(userId, cancellationToken)).ToList();

        if (!cartItems.Any())
        {
            return Result.Failure<OrderDto>("El carrito está vacío");
        }

        // Validate stock and build order items
        var orderItems = new List<OrderItem>();
        decimal subtotal = 0;

        foreach (var cartItem in cartItems)
        {
            // Use loaded product from cart, but get fresh for stock update
            var product = await _productRepository.GetByIdWithDetailsAsync(cartItem.ProductId, cancellationToken);
            if (product == null || !product.IsActive)
            {
                return Result.Failure<OrderDto>($"Producto '{cartItem.Product.Name}' no disponible");
            }

            var variant = product.Variants.FirstOrDefault(v => v.Size == cartItem.Size);
            if (variant == null || variant.Stock < cartItem.Quantity)
            {
                return Result.Failure<OrderDto>($"Stock insuficiente para '{product.Name}' talla {cartItem.Size}");
            }

            // Decrease stock
            variant.Stock -= cartItem.Quantity;

            var primaryImage = product.Images.FirstOrDefault(i => i.IsPrimary)?.Url
                               ?? product.Images.FirstOrDefault()?.Url;

            var itemTotal = product.Price * cartItem.Quantity;
            subtotal += itemTotal;

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductImageUrl = primaryImage,
                Size = cartItem.Size,
                Quantity = cartItem.Quantity,
                UnitPrice = product.Price
            });
        }

        // Calculate shipping (free over 50000)
        decimal shippingCost = subtotal >= 50000 ? 0 : 4990;

        // Create order
        var order = new Order
        {
            OrderNumber = Order.GenerateOrderNumber(),
            UserId = userId,
            Status = OrderStatus.Pending,
            Subtotal = subtotal,
            ShippingCost = shippingCost,
            Total = subtotal + shippingCost,
            ShippingName = request.Shipping.Name,
            ShippingAddress = request.Shipping.Address,
            ShippingCity = request.Shipping.City,
            ShippingRegion = request.Shipping.Region,
            ShippingPostalCode = request.Shipping.PostalCode,
            ShippingPhone = request.Shipping.Phone,
            ShippingNotes = request.Shipping.Notes
        };

        foreach (var item in orderItems)
        {
            order.Items.Add(item);
        }

        await _orderRepository.AddAsync(order, cancellationToken);

        // Clear cart
        _cartRepository.RemoveRange(cartItems);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Return DTO
        var dto = MapToDto(order);
        return Result.Success(dto);
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto(
            order.Id,
            order.OrderNumber,
            order.Status,
            order.CreatedAt,
            order.Subtotal,
            order.ShippingCost,
            order.Total,
            new ShippingInfoDto(
                order.ShippingName,
                order.ShippingAddress,
                order.ShippingCity,
                order.ShippingRegion,
                order.ShippingPostalCode,
                order.ShippingPhone,
                order.ShippingNotes
            ),
            order.TrackingNumber,
            order.ShippedAt,
            order.DeliveredAt,
            order.Items.Select(i => new OrderItemDto(
                i.Id,
                i.ProductName,
                i.ProductImageUrl,
                i.Size,
                i.Quantity,
                i.UnitPrice,
                i.TotalPrice
            ))
        );
    }
}
