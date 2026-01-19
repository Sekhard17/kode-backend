using Kode.Application.Common.Models;
using Kode.Application.Features.Products.DTOs;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Products.Queries.GetProducts;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductListDto>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<PagedResult<ProductListDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        // Get all products with details (includes Images, Variants, Category)
        var allProducts = await _productRepository.GetAllWithDetailsAsync(cancellationToken);

        // Apply filters
        var products = allProducts.Where(p =>
            (request.OnlyActive == false || p.IsActive) &&
            (request.CategoryId == null || p.CategoryId == request.CategoryId) &&
            (request.IsFeatured == null || p.IsFeatured == request.IsFeatured) &&
            (string.IsNullOrEmpty(request.Search) ||
                p.Name.ToLower().Contains(request.Search.ToLower()) ||
                (p.Description != null && p.Description.ToLower().Contains(request.Search.ToLower()))));

        var totalCount = products.Count();

        // Apply pagination
        var pagedProducts = products
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        // Map to DTOs
        var dtos = pagedProducts.Select(p => new ProductListDto(
            p.Id,
            p.Name,
            p.Slug,
            p.Price,
            p.CompareAtPrice,
            p.HasDiscount,
            p.DiscountPercentage,
            p.Images.FirstOrDefault(i => i.IsPrimary)?.Url ?? p.Images.FirstOrDefault()?.Url,
            p.Category?.Name ?? "",
            p.Variants.Any(v => v.Stock > 0)
        ));

        return new PagedResult<ProductListDto>(dtos, totalCount, request.Page, request.PageSize);
    }
}
