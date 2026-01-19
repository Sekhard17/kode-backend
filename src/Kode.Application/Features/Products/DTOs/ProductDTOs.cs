using Kode.Domain.Enums;

namespace Kode.Application.Features.Products.DTOs;

public record ProductDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    decimal Price,
    decimal? CompareAtPrice,
    bool HasDiscount,
    decimal? DiscountPercentage,
    bool IsActive,
    bool IsFeatured,
    Guid CategoryId,
    string CategoryName,
    IEnumerable<ProductImageDto> Images,
    IEnumerable<ProductVariantDto> Variants
);

public record ProductListDto(
    Guid Id,
    string Name,
    string Slug,
    decimal Price,
    decimal? CompareAtPrice,
    bool HasDiscount,
    decimal? DiscountPercentage,
    string? PrimaryImageUrl,
    string CategoryName,
    bool IsAvailable
);

public record ProductImageDto(
    Guid Id,
    string Url,
    string? AltText,
    int DisplayOrder,
    bool IsPrimary
);

public record ProductVariantDto(
    Guid Id,
    Size Size,
    int Stock,
    string? Sku,
    bool IsAvailable
);
