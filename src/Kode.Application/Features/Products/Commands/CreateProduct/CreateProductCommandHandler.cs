using System.Text.RegularExpressions;
using Kode.Application.Common.Models;
using Kode.Application.Features.Products.DTOs;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Products.Commands.CreateProduct;

public partial class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<ProductDto>>
{
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductCommandHandler(
        IRepository<Product> productRepository,
        IRepository<Category> categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ProductDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Verify category exists
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category == null)
        {
            return Result.Failure<ProductDto>("La categoría no existe");
        }

        // Generate slug
        var baseSlug = GenerateSlug(request.Name);
        var slug = await EnsureUniqueSlug(baseSlug, cancellationToken);

        // Create product
        var product = new Product
        {
            Name = request.Name,
            Slug = slug,
            Description = request.Description,
            Price = request.Price,
            CompareAtPrice = request.CompareAtPrice,
            CategoryId = request.CategoryId,
            IsFeatured = request.IsFeatured,
            IsActive = true
        };

        // Add variants
        foreach (var variantDto in request.Variants)
        {
            product.Variants.Add(new ProductVariant
            {
                Size = variantDto.Size,
                Stock = variantDto.Stock,
                Sku = variantDto.Sku
            });
        }

        // Add primary image if provided
        if (!string.IsNullOrEmpty(request.ImageUrl))
        {
            product.Images.Add(new ProductImage
            {
                Url = request.ImageUrl,
                AltText = request.Name,
                IsPrimary = true,
                DisplayOrder = 0
            });
        }

        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Return DTO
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
            category.Name,
            Enumerable.Empty<ProductImageDto>(),
            product.Variants.Select(v => new ProductVariantDto(
                v.Id, v.Size, v.Stock, v.Sku, v.IsAvailable))
        );

        return Result.Success(dto);
    }

    private static string GenerateSlug(string name)
    {
        var slug = name.ToLowerInvariant();
        slug = SlugRegex().Replace(slug, "-");
        slug = MultiDashRegex().Replace(slug, "-");
        return slug.Trim('-');
    }

    private async Task<string> EnsureUniqueSlug(string baseSlug, CancellationToken cancellationToken)
    {
        var slug = baseSlug;
        var counter = 1;

        while (await _productRepository.AnyAsync(p => p.Slug == slug, cancellationToken))
        {
            slug = $"{baseSlug}-{counter}";
            counter++;
        }

        return slug;
    }

    [GeneratedRegex(@"[^a-z0-9\-]")]
    private static partial Regex SlugRegex();

    [GeneratedRegex(@"-+")]
    private static partial Regex MultiDashRegex();
}
