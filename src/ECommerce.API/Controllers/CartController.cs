using ECommerce.Application.Carts.Commands.AddCartItem;
using ECommerce.Application.Carts.Commands.RemoveCartItem;
using ECommerce.Application.Carts.Commands.UpdateCartItem;
using ECommerce.Application.Carts.Queries.GetMyCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ISender _mediator;
    public CartController(ISender mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetMyCart() => Ok(await _mediator.Send(new GetMyCartQuery()));

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(AddCartItemCommand command) => Ok(await _mediator.Send(command));

    [HttpPut("items/{cartItemId}")]
    public async Task<IActionResult> UpdateItem(Guid cartItemId, [FromBody] int quantity)
        => Ok(await _mediator.Send(new UpdateCartItemCommand(cartItemId, quantity)));

    [HttpDelete("items/{cartItemId}")]
    public async Task<IActionResult> RemoveItem(Guid cartItemId)
    {
        await _mediator.Send(new RemoveCartItemCommand(cartItemId));
        return NoContent();
    }
}
