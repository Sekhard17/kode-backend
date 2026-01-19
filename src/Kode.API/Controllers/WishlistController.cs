using Kode.Application.Features.Wishlist.Commands.AddToWishlist;
using Kode.Application.Features.Wishlist.Commands.RemoveFromWishlist;
using Kode.Application.Features.Wishlist.Queries.GetWishlist;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kode.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly IMediator _mediator;

    public WishlistController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtener mi lista de deseos
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetWishlist()
    {
        var result = await _mediator.Send(new GetWishlistQuery());
        return Ok(result);
    }

    /// <summary>
    /// Agregar producto a lista de deseos
    /// </summary>
    [HttpPost("{productId:guid}")]
    public async Task<IActionResult> AddToWishlist(Guid productId)
    {
        var result = await _mediator.Send(new AddToWishlistCommand(productId));

        return result.IsSuccess
            ? Ok(new { message = "Producto agregado a tu lista de deseos" })
            : BadRequest(new { errors = result.Errors });
    }

    /// <summary>
    /// Eliminar producto de lista de deseos
    /// </summary>
    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> RemoveFromWishlist(Guid productId)
    {
        var result = await _mediator.Send(new RemoveFromWishlistCommand(productId));

        return result.IsSuccess
            ? Ok(new { message = "Producto eliminado de tu lista de deseos" })
            : NotFound(new { errors = result.Errors });
    }
}
