using ECommerce.Application.Payments.Commands.CreatePaymentIntent;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly ISender _mediator;
    public PaymentsController(ISender mediator) => _mediator = mediator;

    [HttpPost("create-intent")]
    public async Task<IActionResult> CreateIntent(CreatePaymentIntentCommand command)
        => Ok(await _mediator.Send(command));
}
