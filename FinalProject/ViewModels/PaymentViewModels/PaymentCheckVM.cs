using FinalProject.Enums;

namespace FinalProject.ViewModels;

public class PaymentCheckVM
{
    public string Token { get; set; } = null!;
    public int ID { get; set; }
    public PaymentStatuses STATUS { get; set; }
}
