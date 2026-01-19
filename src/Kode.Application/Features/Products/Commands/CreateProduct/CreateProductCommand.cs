using Kode.Application.Common.Models;
using Kode.Application.Features.Products.DTOs;
using Kode.Domain.Enums;
using MediatR;

namespace Kode.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    decimal? CompareAtPrice,
    Guid CategoryId,
    bool IsFeatured,
    string? ImageUrl,
    List<CreateProductVariantDto> Variants
) : IRequest<Result<ProductDto>>;

public record CreateProductVariantDto(
    Size Size,
    int Stock,
    string? Sku
);
