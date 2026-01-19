using Kode.Application.Common.Models;
using Kode.Application.Features.Orders.DTOs;
using MediatR;

namespace Kode.Application.Features.Orders.Queries.GetOrders;

public record GetMyOrdersQuery(
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResult<OrderListDto>>;
