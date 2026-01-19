using Kode.Application.Common.Models;
using Kode.Domain.Enums;
using MediatR;

namespace Kode.Application.Features.Cart.Commands.UpdateCartItem;

public record UpdateCartItemCommand(
    Guid CartItemId,
    int Quantity
) : IRequest<Result>;
