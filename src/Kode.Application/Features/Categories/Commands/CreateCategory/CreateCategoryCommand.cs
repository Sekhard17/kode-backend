using Kode.Application.Common.Models;
using Kode.Application.Features.Categories.DTOs;
using MediatR;

namespace Kode.Application.Features.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(
    string Name,
    string? Description,
    string? ImageUrl,
    int DisplayOrder = 0
) : IRequest<Result<CategoryDto>>;
