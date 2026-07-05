using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Enums;
using ECommerce.Infrastructure.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/webhooks/stripe")]
public class StripeWebhookController : ControllerBase
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly StripeSettings _stripeSettings;
    private readonly ILogger<StripeWebhookController> _logger;

    public StripeWebhookController(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IOptions<StripeSettings> stripeSettings,
        ILogger<StripeWebhookController> logger)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _stripeSettings = stripeSettings.Value;
        _logger = logger;
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Handle()
    {
        var json = await new StreamReader(Request.Body).ReadToEndAsync();

        Event stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(
                json, Request.Headers["Stripe-Signature"], _stripeSettings.WebhookSecret);
        }
        catch (StripeException ex)
        {
            _logger.LogWarning(ex, "Stripe webhook signature verification failed.");
            return BadRequest();
        }

        if (stripeEvent.Type == "payment_intent.succeeded")
        {
            var intent = (PaymentIntent)stripeEvent.Data.Object;
            var payment = await _paymentRepository.GetByPaymentIntentIdAsync(intent.Id);

            if (payment is not null)
            {
                payment.Status = PaymentStatus.Succeeded;
                _paymentRepository.Update(payment);

                var order = await _orderRepository.GetByIdAsync(payment.OrderId);
                if (order is not null)
                {
                    order.Status = OrderStatus.Confirmed;
                    _orderRepository.Update(order);
                }

                await _unitOfWork.SaveChangesAsync(CancellationToken.None);
                _logger.LogInformation("Payment {PaymentIntentId} succeeded for order {OrderId}", intent.Id, payment.OrderId);
            }
        }
        else if (stripeEvent.Type == "payment_intent.payment_failed")
        {
            var intent = (PaymentIntent)stripeEvent.Data.Object;
            var payment = await _paymentRepository.GetByPaymentIntentIdAsync(intent.Id);

            if (payment is not null)
            {
                payment.Status = PaymentStatus.Failed;
                _paymentRepository.Update(payment);
                await _unitOfWork.SaveChangesAsync(CancellationToken.None);
                _logger.LogWarning("Payment {PaymentIntentId} failed for order {OrderId}", intent.Id, payment.OrderId);
            }
        }

        return Ok();
    }
}
