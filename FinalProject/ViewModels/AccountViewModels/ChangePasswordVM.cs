namespace FinalProject.ViewModels
{
    public class ChangePasswordVM
    {
		public string CurrentPassword { get; set; } = null!;
		public string NewPassword { get; set; } = null!;
		public string RepeatNewPassword { get; set; } = null!;
	}
}