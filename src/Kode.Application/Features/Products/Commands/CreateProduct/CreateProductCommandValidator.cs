using FluentValidation;

namespace Kode.Application.Features.Products.Commands.CreateProduct;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("El precio debe ser mayor a 0");

        RuleFor(x => x.CompareAtPrice)
            .GreaterThan(x => x.Price)
            .When(x => x.CompareAtPrice.HasValue)
            .WithMessage("El precio de comparación debe ser mayor al precio actual");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("La categoría es requerida");

        RuleFor(x => x.Variants)
            .NotEmpty().WithMessage("Debe incluir al menos una variante (talla)")
            .Must(v => v.Select(x => x.Size).Distinct().Count() == v.Count)
            .WithMessage("No puede haber tallas duplicadas");

        RuleForEach(x => x.Variants).ChildRules(variant =>
        {
            variant.RuleFor(v => v.Stock)
                .GreaterThanOrEqualTo(0).WithMessage("El stock no puede ser negativo");
        });
    }
}
