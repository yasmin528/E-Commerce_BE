namespace ECommerce.Domain.Entities;

public class Cart : BaseEntity
{
    public string CustomerId { get; set; } = default!;
    public List<CartItem> CartItems { get; set; } = new();
}
