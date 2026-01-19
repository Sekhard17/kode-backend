using Kode.Application.Common.Models;
using Kode.Application.Features.Orders.DTOs;
using MediatR;

namespace Kode.Application.Features.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(Guid OrderId) : IRequest<Result<OrderDto>>;
