using Kode.Domain.Enums;

namespace Kode.Application.Features.Orders.DTOs;

public record OrderDto(
    Guid Id,
    string OrderNumber,
    OrderStatus Status,
    DateTime CreatedAt,
    decimal Subtotal,
    decimal ShippingCost,
    decimal Total,
    ShippingInfoDto ShippingInfo,
    string? TrackingNumber,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    IEnumerable<OrderItemDto> Items
);

public record OrderListDto(
    Guid Id,
    string OrderNumber,
    OrderStatus Status,
    DateTime CreatedAt,
    decimal Total,
    int ItemCount,
    string? FirstItemImage
);

public record OrderItemDto(
    Guid Id,
    string ProductName,
    string? ProductImageUrl,
    Size Size,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice
);

public record ShippingInfoDto(
    string Name,
    string Address,
    string City,
    string Region,
    string PostalCode,
    string Phone,
    string? Notes
);

public record CreateOrderShippingDto(
    string Name,
    string Address,
    string City,
    string Region,
    string PostalCode,
    string Phone,
    string? Notes
);
