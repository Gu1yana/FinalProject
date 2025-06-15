namespace FinalProject.ViewModels
{
    public class LoginVM
    {
        public string UsernameOrEmail { get; set; } = null!;
        public bool RememberMe { get; set; }
        public string Password { get; set; } = null!;
    }
}