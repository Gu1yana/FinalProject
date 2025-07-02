namespace FinalProject.ViewModels
{
    public class UserProfileVM
    {
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? ProfileImageUrl { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public IFormFile? NewImage { get; set; }
    }
}
