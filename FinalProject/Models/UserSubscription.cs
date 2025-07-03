using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class UserSubscription : BaseEntity
    {
        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;
        public int SubscriptionPlanId { get; set; }
        public SubscriptionPlan SubscriptionPlan { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive => DateTime.UtcNow >= StartDate && DateTime.UtcNow <= EndDate;
        public int? PaymentId { get; set; }
        public string? Token { get; set; }
        public bool IsPaid { get; set; } = false;
    }
}