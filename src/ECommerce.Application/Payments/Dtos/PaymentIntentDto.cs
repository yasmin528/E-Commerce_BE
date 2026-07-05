namespace ECommerce.Application.Payments.Dtos;

public class PaymentIntentDto
{
    public string ClientSecret { get; set; } = default!;
    public decimal Amount { get; set; }
}
