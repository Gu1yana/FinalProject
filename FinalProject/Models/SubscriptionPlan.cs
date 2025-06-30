using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class SubscriptionPlan: BaseAuditableEntity
	{
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
        public ICollection<UserSubscription> UserSubscriptions { get; set; } = new List<UserSubscription>();
    }
}