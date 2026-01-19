using Kode.Application.Common.Models;
using Kode.Domain.Enums;
using MediatR;

namespace Kode.Application.Features.Cart.Commands.AddToCart;

public record AddToCartCommand(
    Guid ProductId,
    Size Size,
    int Quantity = 1
) : IRequest<Result>;
