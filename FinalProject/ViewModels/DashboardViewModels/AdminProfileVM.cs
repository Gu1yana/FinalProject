namespace FinalProject.ViewModels;
public class AdminProfileVM:UserProfileVM
{
    public IFormFile? NewImage { get; set; }
    public string? ProfileImageUrl { get; set; }
    public decimal? TotalBalance { get; set; }
    public int? SubscriptionCount { get; set; }
}