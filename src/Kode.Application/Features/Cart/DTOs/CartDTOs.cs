using Kode.Domain.Enums;

namespace Kode.Application.Features.Cart.DTOs;

public record CartDto(
    IEnumerable<CartItemDto> Items,
    decimal Subtotal,
    int TotalItems
);

public record CartItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string ProductSlug,
    string? ProductImageUrl,
    decimal UnitPrice,
    Size Size,
    int Quantity,
    decimal TotalPrice,
    bool IsAvailable,
    int AvailableStock
);
