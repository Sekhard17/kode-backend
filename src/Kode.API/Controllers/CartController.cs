using Kode.Application.Features.Cart.Commands.AddToCart;
using Kode.Application.Features.Cart.Commands.RemoveFromCart;
using Kode.Application.Features.Cart.Commands.UpdateCartItem;
using Kode.Application.Features.Cart.Queries.GetCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kode.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly IMediator _mediator;

    public CartController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener carrito del usuario actual
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var result = await _mediator.Send(new GetCartQuery());
        return Ok(result);
    }

    /// <summary>
    /// Agregar producto al carrito
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartCommand command)
    {
        var result = await _mediator.Send(command);

        return result.IsSuccess
            ? Ok(new { message = "Producto agregado al carrito" })
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>
    /// Actualizar cantidad de un item
    /// </summary>
    [HttpPut("{cartItemId:guid}")]
    public async Task<IActionResult> UpdateItem(Guid cartItemId, [FromBody] UpdateCartItemRequest request)
    {
        var result = await _mediator.Send(new UpdateCartItemCommand(cartItemId, request.Quantity));

        return result.IsSuccess
            ? Ok(new { message = "Carrito actualizado" })
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>
    /// Eliminar item del carrito
    /// </summary>
    [HttpDelete("{cartItemId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid cartItemId)
    {
        var result = await _mediator.Send(new RemoveFromCartCommand(cartItemId));

        return result.IsSuccess
            ? Ok(new { message = "Item eliminado" })
            : BadRequest(new { errors = result.Errors });
    }
}

public record UpdateCartItemRequest(int Quantity);
