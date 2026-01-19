using Kode.Application.Features.Categories.DTOs;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Categories.Queries.GetCategories;

public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, IEnumerable<CategoryListDto>>
{
    private readonly IRepository<Category> _categoryRepository;

    public GetCategoriesQueryHandler(IRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<CategoryListDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _categoryRepository.FindAsync(
            c => request.OnlyActive == false || c.IsActive,
            cancellationToken);

        return categories
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryListDto(
                c.Id,
                c.Name,
                c.Slug,
                c.ImageUrl,
                c.Products.Count));
    }
}
