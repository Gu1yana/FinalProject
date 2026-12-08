using AutoMapper;
using CloudinaryDotNet.Actions;
using CloudinaryDotNet;
using FinalProject.DataAccesLayer;
using FinalProject.Services;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.AccessControl;
using System.Security.Claims;

namespace FinalProject.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly CloudinaryService _cloudinaryService;
    private readonly IAccountService _accountService;


    public DashboardController( UserManager<AppUser> userManager, 
        AppDbContext context, IMapper mapper, 
        CloudinaryService cloudinaryService, 
        IAccountService accountService)
    {
        _userManager = userManager;
        _context = context;
        _mapper = mapper;
        _cloudinaryService = cloudinaryService;
        _accountService = accountService;
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null || !await _userManager.IsInRoleAsync(user, "Admin"))
        {
            return Forbid();
        }

        var paidSubscriptions = await _context.UserSubscriptions
            .Include(us => us.SubscriptionPlan)
            .Where(us => us.IsPaid)
            .ToListAsync();

        var totalBalance = paidSubscriptions.Sum(us => us.SubscriptionPlan.Price);
        var subscriptionCount = paidSubscriptions.Count;

        AdminProfileVM vm = new AdminProfileVM
        {
            Username = user.UserName,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            ProfileImageUrl = user.ProfileImageUrl,
            PlanName = null,
            PlanStartDate = null,
            PlanEndDate = null,
            TotalBalance = totalBalance,
            SubscriptionCount = subscriptionCount
        };

        return View(vm);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(AdminProfileVM vm)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return NotFound();

        if (vm.NewImage != null && vm.NewImage.Length > 0)
        {
            // Əvvəlki şəkli silmək (əgər default deyilsə və varsa)
            if (!string.IsNullOrEmpty(user.ProfileImageUrl) &&
                !user.ProfileImageUrl.Contains("deafult-img_c7wns4.webp")) // sənin default şəkilinin adı
            {
                await _cloudinaryService.FileDeleteAsync(user.ProfileImageUrl);
            }

            // Yeni şəkli Cloudinary-ə yüklə və linki götür
            var uploadedUrl = await _cloudinaryService.FileCreateAsync(vm.NewImage);
            user.ProfileImageUrl = uploadedUrl;
            await _userManager.UpdateAsync(user);
        }

        return RedirectToAction(nameof(Profile));
    }
    public IActionResult ChangePassword() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordVM model)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var result = await _accountService.ChangePasswordAsync(userId, model.CurrentPassword, model.NewPassword, model.RepeatNewPassword);

        if (result.Success)
        {
            TempData["Success"] = "Parol uğurla dəyişdirildi!";
            return RedirectToAction("Profile");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(error.Key, error.Value);
        }

        return View(model);
    }

}