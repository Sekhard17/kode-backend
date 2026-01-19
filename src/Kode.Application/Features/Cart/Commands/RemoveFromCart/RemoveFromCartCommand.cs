using Kode.Application.Common.Models;
using MediatR;

namespace Kode.Application.Features.Cart.Commands.RemoveFromCart;

public record RemoveFromCartCommand(Guid CartItemId) : IRequest<Result>;
