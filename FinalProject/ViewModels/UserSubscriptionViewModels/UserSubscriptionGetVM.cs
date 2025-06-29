namespace FinalProject.ViewModels
{
    public class UserSubscriptionGetVM:BaseVM
    {
        public int SubscriptionPlanId { get; set; }
        public string SubscriptionPlanName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
    }
}