using ECommerce.Domain.Entities;

namespace ECommerce.Application.Common.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetByCustomerIdAsync(string customerId);
    Task AddAsync(Cart cart);
    void Update(Cart cart);
    void Delete(Cart cart);
}
