using System.ComponentModel.DataAnnotations;

namespace FinalProject.ViewModels
{
	public class UserSubscriptionPaymentVM
	{
		public int PlanId { get; set; }
		public string PlanName { get; set; } = null!;
		public decimal Price { get; set; }
		public int DurationInDays { get; set; }
		public string CardNumber { get; set; } = null!;
		public int ExpMonth { get; set; }
		public int ExpYear { get; set; }
		public string Cvc { get; set; } = null!;
    }
}