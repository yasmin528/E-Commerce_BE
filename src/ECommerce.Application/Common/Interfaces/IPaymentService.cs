using ECommerce.Domain.Enums;

namespace ECommerce.Application.Common.Interfaces;

public interface IPaymentService
{
    Task<(string PaymentIntentId, string ClientSecret)> CreatePaymentIntentAsync(decimal amount, string currency, CancellationToken ct);
    Task<PaymentStatus> GetPaymentStatusAsync(string paymentIntentId, CancellationToken ct);
}
