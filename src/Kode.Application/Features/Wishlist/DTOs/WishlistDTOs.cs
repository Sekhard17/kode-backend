namespace Kode.Application.Features.Wishlist.DTOs;

public record WishlistDto(
    IEnumerable<WishlistItemDto> Items,
    int TotalItems
);

public record WishlistItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string ProductSlug,
    string? ProductImageUrl,
    decimal Price,
    decimal? CompareAtPrice,
    bool HasDiscount,
    bool IsAvailable,
    DateTime AddedAt
);
