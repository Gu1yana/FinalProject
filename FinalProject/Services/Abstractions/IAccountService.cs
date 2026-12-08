namespace FinalProject.Services;

public class ChangePasswordResult
{
    public bool Success { get; set; }
    public Dictionary<string, string> Errors { get; set; } = new();
}
public interface IAccountService
{
    Task<ChangePasswordResult> ChangePasswordAsync(string userId, string currentPassword, string newPassword, string repeatNewPassword);
}