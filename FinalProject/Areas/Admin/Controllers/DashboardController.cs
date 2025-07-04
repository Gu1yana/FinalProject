using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
	private readonly UserManager<AppUser> _userManager;

	public DashboardController(UserManager<AppUser> userManager)
	{
		_userManager = userManager;
	}

	public async Task<IActionResult> Profile()
	{
		var user = await _userManager.GetUserAsync(User);
		if (user == null || !await _userManager.IsInRoleAsync(user, "Admin"))
		{
			// İstifadəçi tapılmadı və ya Admin deyil
			return Forbid();
		}

		UserProfileVM vm = new UserProfileVM
		{
			Username = user.UserName,
			Email = user.Email,
			FirstName = user.FirstName,
			LastName = user.LastName,
			ProfileImageUrl = user.ProfileImageUrl
			// digər propertilər
		};

		return View(vm);
	}
}