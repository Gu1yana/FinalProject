namespace FinalProject.ViewModels
{
    public class SubscriptionPlanGetVM:BaseVM
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int DurationInDays { get; set; }
    }
}