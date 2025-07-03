using FinalProject.ViewModels;
using System.Security.Claims;

namespace FinalProject.UIServices;

public interface ILayoutService
{
	Task<LayoutUserVM> GetCurrentUserAsync();
}