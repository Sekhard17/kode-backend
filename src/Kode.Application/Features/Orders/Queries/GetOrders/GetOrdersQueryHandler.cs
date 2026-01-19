using Kode.Application.Common.Interfaces;
using Kode.Application.Common.Models;
using Kode.Application.Features.Orders.DTOs;
using Kode.Domain.Entities;
using Kode.Domain.Interfaces;
using MediatR;

namespace Kode.Application.Features.Orders.Queries.GetOrders;

public class GetMyOrdersQueryHandler : IRequestHandler<GetMyOrdersQuery, PagedResult<OrderListDto>>
{
    private readonly IRepository<Order> _orderRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetMyOrdersQueryHandler(
        IRepository<Order> orderRepository,
        ICurrentUserService currentUserService)
    {
        _orderRepository = orderRepository;
        _currentUserService = currentUserService;
    }

    public async Task<PagedResult<OrderListDto>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException("Usuario no autenticado");

        var orders = await _orderRepository.FindAsync(o => o.UserId == userId, cancellationToken);
        var totalCount = orders.Count();

        var pagedOrders = orders
            .OrderByDescending(o => o.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var dtos = pagedOrders.Select(o => new OrderListDto(
            o.Id,
            o.OrderNumber,
            o.Status,
            o.CreatedAt,
            o.Total,
            o.Items.Sum(i => i.Quantity),
            o.Items.FirstOrDefault()?.ProductImageUrl
        ));

        return new PagedResult<OrderListDto>(dtos, totalCount, request.Page, request.PageSize);
    }
}
