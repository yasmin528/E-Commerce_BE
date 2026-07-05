using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly ApplicationDbContext _context;

    public PaymentRepository(ApplicationDbContext context) => _context = context;

    public async Task<Payment?> GetByOrderIdAsync(Guid orderId)
        => await _context.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId);

    public async Task<Payment?> GetByPaymentIntentIdAsync(string paymentIntentId)
        => await _context.Payments.FirstOrDefaultAsync(p => p.StripePaymentIntentId == paymentIntentId);

    public async Task AddAsync(Payment payment) => await _context.Payments.AddAsync(payment);

    public void Update(Payment payment) => _context.Payments.Update(payment);
}
