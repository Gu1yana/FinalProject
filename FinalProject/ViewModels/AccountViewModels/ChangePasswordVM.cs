namespace FinalProject.ViewModels.AccountViewModels
{
    public class ChangePasswordVM
    {
        public string Email { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
        public string RepeatNewPAssword { get; set; } = null!;
    }
}
