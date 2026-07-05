using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class CartRepository : ICartRepository
{
    private readonly ApplicationDbContext _context;

    public CartRepository(ApplicationDbContext context) => _context = context;

    public async Task<Cart?> GetByCustomerIdAsync(string customerId)
        => await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

    public async Task AddAsync(Cart cart) => await _context.Carts.AddAsync(cart);

    public void Update(Cart cart) => _context.Carts.Update(cart);

    public void Delete(Cart cart) => _context.Carts.Remove(cart);
}
