namespace FinalProject.ViewModels;

public class PaymentResponseVM
{
    public OrderVM Order { get; set; } = null!;
    public string? Token { get; set; }
    public int Id { get; set; }
}
