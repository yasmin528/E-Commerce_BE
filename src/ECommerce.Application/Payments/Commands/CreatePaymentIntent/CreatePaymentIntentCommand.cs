using ECommerce.Application.Payments.Dtos;
using MediatR;

namespace ECommerce.Application.Payments.Commands.CreatePaymentIntent;

public record CreatePaymentIntentCommand(Guid OrderId) : IRequest<PaymentIntentDto>;
