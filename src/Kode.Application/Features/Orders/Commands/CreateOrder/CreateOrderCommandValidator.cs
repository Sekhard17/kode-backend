using FluentValidation;

namespace Kode.Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.Shipping.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

        RuleFor(x => x.Shipping.Address)
            .NotEmpty().WithMessage("La dirección es requerida")
            .MaximumLength(200).WithMessage("La dirección no puede exceder 200 caracteres");

        RuleFor(x => x.Shipping.City)
            .NotEmpty().WithMessage("La ciudad es requerida")
            .MaximumLength(50).WithMessage("La ciudad no puede exceder 50 caracteres");

        RuleFor(x => x.Shipping.Region)
            .NotEmpty().WithMessage("La región es requerida")
            .MaximumLength(50).WithMessage("La región no puede exceder 50 caracteres");

        RuleFor(x => x.Shipping.PostalCode)
            .NotEmpty().WithMessage("El código postal es requerido")
            .MaximumLength(10).WithMessage("El código postal no puede exceder 10 caracteres");

        RuleFor(x => x.Shipping.Phone)
            .NotEmpty().WithMessage("El teléfono es requerido")
            .Matches(@"^\+?[0-9]{8,15}$").WithMessage("El teléfono no es válido");
    }
}
