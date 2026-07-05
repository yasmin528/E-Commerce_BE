namespace ECommerce.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public List<Product> Products { get; set; } = new();
}
