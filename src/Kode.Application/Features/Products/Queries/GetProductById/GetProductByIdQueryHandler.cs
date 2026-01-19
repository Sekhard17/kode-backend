using Kode.Application.Common.Models;
using Kode.Application.Features.Products.DTOs;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Products.Queries.GetProductById;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Result<ProductDto>>
{
    private readonly IRepository<Product> _productRepository;

    public GetProductByIdQueryHandler(IRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);

        if (product == null)
        {
            return Result.Failure<ProductDto>("Producto no encontrado");
        }

        var dto = MapToDto(product);
        return Result.Success(dto);
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.Slug,
            product.Description,
            product.Price,
            product.CompareAtPrice,
            product.HasDiscount,
            product.DiscountPercentage,
            product.IsActive,
            product.IsFeatured,
            product.CategoryId,
            product.Category?.Name ?? "",
            product.Images.OrderBy(i => i.DisplayOrder).Select(i => new ProductImageDto(
                i.Id, i.Url, i.AltText, i.DisplayOrder, i.IsPrimary)),
            product.Variants.Select(v => new ProductVariantDto(
                v.Id, v.Size, v.Stock, v.Sku, v.IsAvailable))
        );
    }
}

public class GetProductBySlugQueryHandler : IRequestHandler<GetProductBySlugQuery, Result<ProductDto>>
{
    private readonly IRepository<Product> _productRepository;

    public GetProductBySlugQueryHandler(IRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<ProductDto>> Handle(GetProductBySlugQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.FirstOrDefaultAsync(
            p => p.Slug == request.Slug, cancellationToken);

        if (product == null)
        {
            return Result.Failure<ProductDto>("Producto no encontrado");
        }

        var dto = new ProductDto(
            product.Id,
            product.Name,
            product.Slug,
            product.Description,
            product.Price,
            product.CompareAtPrice,
            product.HasDiscount,
            product.DiscountPercentage,
            product.IsActive,
            product.IsFeatured,
            product.CategoryId,
            product.Category?.Name ?? "",
            product.Images.OrderBy(i => i.DisplayOrder).Select(i => new ProductImageDto(
                i.Id, i.Url, i.AltText, i.DisplayOrder, i.IsPrimary)),
            product.Variants.Select(v => new ProductVariantDto(
                v.Id, v.Size, v.Stock, v.Sku, v.IsAvailable))
        );

        return Result.Success(dto);
    }
}
