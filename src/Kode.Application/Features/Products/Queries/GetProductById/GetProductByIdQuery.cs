using Kode.Application.Common.Models;
using Kode.Application.Features.Products.DTOs;
using MediatR;

namespace Kode.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<Result<ProductDto>>;

public record GetProductBySlugQuery(string Slug) : IRequest<Result<ProductDto>>;
