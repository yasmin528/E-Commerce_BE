using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class ProductRepository : RepositoryBase<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }

    public async Task<List<Product>> GetByCategoryAsync(Guid categoryId)
        => await _dbSet.Where(p => p.CategoryId == categoryId).ToListAsync();
}
