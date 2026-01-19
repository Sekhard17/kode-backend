using Kode.Application.Common.Interfaces;
using Kode.Application.Common.Models;
using Kode.Application.Features.Orders.DTOs;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Orders.Queries.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>
{
    private readonly IRepository<Order> _orderRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetOrderByIdQueryHandler(
        IRepository<Order> orderRepository,
        ICurrentUserService currentUserService)
    {
        _orderRepository = orderRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuario no autenticado");
        var role = _currentUserService.Role;

        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (order == null)
        {
            return Result.Failure<OrderDto>("Pedido no encontrado");
        }

        // Users can only see their own orders unless they're admin
        if (order.UserId != userId && role != "Admin" && role != "SuperAdmin")
        {
            return Result.Failure<OrderDto>("Pedido no encontrado");
        }

        var dto = new OrderDto(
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

        return Result.Success(dto);
    }
}
