using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByOrderIdAsync(Guid orderId);
    Task<Payment?> GetByPaymentIntentIdAsync(string paymentIntentId);
    Task AddAsync(Payment payment);
    void Update(Payment payment);
}
