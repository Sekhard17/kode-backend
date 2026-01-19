using Kode.Application.Features.Categories.DTOs;
using MediatR;

namespace Kode.Application.Features.Categories.Queries.GetCategories;

public record GetCategoriesQuery(
    bool OnlyActive = true
) : IRequest<IEnumerable<CategoryListDto>>;
