using Kode.Application.Common.Models;
using MediatR;

namespace Kode.Application.Features.Products.Queries.GetProducts;

public record GetProductsQuery(
    string? Search = null,
    Guid? CategoryId = null,
    bool? IsFeatured = null,
    bool OnlyActive = true,
    int Page = 1,
    int PageSize = 12
) : IRequest<PagedResult<DTOs.ProductListDto>>;
