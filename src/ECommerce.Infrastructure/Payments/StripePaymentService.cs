using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Enums;
using Microsoft.Extensions.Options;
using Stripe;

namespace ECommerce.Infrastructure.Payments;

public class StripePaymentService : IPaymentService
{
    public StripePaymentService(IOptions<StripeSettings> settings)
    {
        StripeConfiguration.ApiKey = settings.Value.SecretKey;
    }

    public async Task<(string PaymentIntentId, string ClientSecret)> CreatePaymentIntentAsync(
        decimal amount, string currency, CancellationToken ct)
    {
        var options = new PaymentIntentCreateOptions
        {
            Amount = (long)(amount * 100),
            Currency = currency,
            AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions { Enabled = true }
        };

        var service = new PaymentIntentService();
        var intent = await service.CreateAsync(options, cancellationToken: ct);

        return (intent.Id, intent.ClientSecret);
    }

    public async Task<PaymentStatus> GetPaymentStatusAsync(string paymentIntentId, CancellationToken ct)
    {
        var service = new PaymentIntentService();
        var intent = await service.GetAsync(paymentIntentId, cancellationToken: ct);

        return intent.Status switch
        {
            "succeeded" => PaymentStatus.Succeeded,
            "canceled" => PaymentStatus.Failed,
            _ => PaymentStatus.Pending
        };
    }
}
