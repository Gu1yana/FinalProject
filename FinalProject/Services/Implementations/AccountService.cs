using Microsoft.AspNetCore.Identity;

namespace FinalProject.Services;

public class AccountService : IAccountService
{
    private readonly UserManager<AppUser> _userManager;
    public AccountService(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }
    public async Task<ChangePasswordResult> ChangePasswordAsync(string userId, string currentPassword, string newPassword, string repeatNewPassword)
    {
        var result = new ChangePasswordResult();
        if (newPassword != repeatNewPassword)
            result.Errors.Add("RepeatNewPassword", "Password and repeat password do not match.");
        if (currentPassword == newPassword)
            result.Errors.Add("NewPassword", "Password and New Password cannot be the same.");
        if (result.Errors.Count > 0)
        {
            result.Success = false;
            return result;
        }
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            result.Errors.Add("", "User not found.");
            result.Success = false;
            return result;
        }
        var identityResult = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (identityResult.Succeeded)
        {
            result.Success = true;
            return result;
        }
        foreach (var error in identityResult.Errors)
        {
            if (error.Code == "PasswordMismatch" || error.Description.ToLower().Contains("current password") || error.Description.ToLower().Contains("incorrect"))
                result.Errors.Add("CurrentPassword", "The old password is incorrect.");
            else if (error.Code?.ToLower().Contains("password") == true)
                result.Errors.Add("NewPassword", error.Description);
            else
                result.Errors.Add("", error.Description);
        }
        result.Success = false;
        return result;
    }
}