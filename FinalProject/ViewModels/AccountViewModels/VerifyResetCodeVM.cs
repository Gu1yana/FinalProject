namespace FinalProject.ViewModels;

public class VerifyResetCodeVM
{
	public string Email { get; set; } = null!;
	public string Code { get; set; } = null!;
	public string NewPassword { get; set; } = null!;
	public string RepeatNewPassword { get; set; } = null!;
}
