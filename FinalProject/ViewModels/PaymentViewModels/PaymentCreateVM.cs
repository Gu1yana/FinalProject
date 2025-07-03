namespace FinalProject.ViewModels;

public class PaymentCreateVM
{
    public decimal Amount { get; set; }
    public string Description { get; set; } = null!;
    public int SubscriptionId { get; set; }
}