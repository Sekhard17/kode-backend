using Kode.Application.Common.Models;
using Kode.Application.Features.Categories.DTOs;
using MediatR;

namespace Kode.Application.Features.Categories.Queries.GetCategoryById;

public record GetCategoryByIdQuery(Guid Id) : IRequest<Result<CategoryDto>>;

public record GetCategoryBySlugQuery(string Slug) : IRequest<Result<CategoryDto>>;
