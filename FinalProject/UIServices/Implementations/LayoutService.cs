using FinalProject.ViewModels;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace FinalProject.UIServices;
internal class LayoutService : ILayoutService
{
	private readonly UserManager<AppUser> _userManager;
	private readonly IHttpContextAccessor _contextAccessor;
	// digər service-lər...
	public LayoutService(UserManager<AppUser> userManager /*, digər servislər*/, IHttpContextAccessor contextAccessor)
	{
		_userManager = userManager;
		_contextAccessor = contextAccessor;
		// digər servisləri set et
	}

	public async Task<LayoutUserVM> GetCurrentUserAsync()
	{
		var user = await _userManager.GetUserAsync(_contextAccessor.HttpContext?.User ?? new());

		if (user is null)
			return new();

		return new LayoutUserVM
		{
			UserName = user!.UserName!,
			ProfileImageUrl = user.ProfileImageUrl
		};
	}
}