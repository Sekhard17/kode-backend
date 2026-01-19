namespace Kode.Application.Features.Categories.DTOs;

public record CategoryDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    string? ImageUrl,
    bool IsActive,
    int DisplayOrder,
    int ProductCount
);

public record CategoryListDto(
    Guid Id,
    string Name,
    string Slug,
    string? ImageUrl,
    int ProductCount
);
