using Kode.Application.Features.Orders.Commands.CreateOrder;
using Kode.Application.Features.Orders.Queries.GetOrderById;
using Kode.Application.Features.Orders.Queries.GetOrders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kode.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener mis pedidos
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetMyOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _mediator.Send(new GetMyOrdersQuery(page, pageSize));
        return Ok(result);
    }

    /// <summary>
    /// Obtener pedido por ID
    /// </summary>
    [HttpGet("{orderId:guid}")]
    public async Task<IActionResult> GetById(Guid orderId)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(orderId));

        return result.IsSuccess
            ? Ok(result.Value)
            : NotFound(new { errors = result.Errors });
    }

    /// <summary>
    /// Crear pedido desde el carrito
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
    {
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { orderId = result.Value!.Id }, result.Value)
            : BadRequest(new { errors = result.Errors });
    }
}
