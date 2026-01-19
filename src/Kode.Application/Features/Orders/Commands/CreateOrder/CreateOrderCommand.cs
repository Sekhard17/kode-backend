using Kode.Application.Common.Models;
using Kode.Application.Features.Orders.DTOs;
using MediatR;

namespace Kode.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderCommand(
    CreateOrderShippingDto Shipping
) : IRequest<Result<OrderDto>>;
