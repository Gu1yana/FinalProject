using AutoMapper;
using FinalProject.Services;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace FinalProject.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IMapper _mapper;
    private readonly CloudinaryService _cloudinaryService;

    public AccountController(UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        IMapper mapper,
        CloudinaryService cloudinaryService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _mapper = mapper;
        _cloudinaryService = cloudinaryService;
    }
    public IActionResult Login()
    {
        return View();
    }
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM vm)
    {
        if (!ModelState.IsValid) return View(vm);

        AppUser user = new()
        {
            UserName = vm.Username,
            Email = vm.Email,
            FirstName=vm.FirstName,
            LastName=vm.LastName
        };
        var result = await _userManager.CreateAsync(user, vm.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(vm);
        }
        await _userManager.AddToRoleAsync(user, "User");
        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm, string? ReturnUrl)
    { 
        if (!ModelState.IsValid) return View(vm);

        AppUser? user = null;
        if (vm.UsernameOrEmail.Contains('@'))
        {
            user = await _userManager.FindByEmailAsync(vm.UsernameOrEmail);
        }
        else
        {
            user = await _userManager.FindByNameAsync(vm.UsernameOrEmail);
        }
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Incorrect email/username or password.");
            return View(vm);
        }
        var result = await _signInManager.PasswordSignInAsync(user.UserName, vm.Password, vm.RememberMe,lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Your account has been temporarily locked. Please try again later");
                return View(vm);
            }
            if (result.IsNotAllowed)
            {
                ModelState.AddModelError(string.Empty, "You are not allowed to log in. Please verify your email.");
                return View(vm);
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Incorrect email/username or password.");
                return View(vm);
            }
        }
        if(!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
           return LocalRedirect(ReturnUrl);
        
        return RedirectToAction("Index", "Home");
    }
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return RedirectToAction("Login");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        var vm = new UserProfileVM
        {
            Username = user.UserName,
            Email = user.Email,
            ProfileImageUrl = user.ProfileImageUrl,
        };

        return View(vm);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(UserProfileVM vm)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        // Şəkil dəyişirsə və default deyilsə köhnə şəkli sil
        if (vm.NewImage != null)
        {
            if (!string.IsNullOrEmpty(user.ProfileImageUrl) &&
                user.ProfileImageUrl != "uploads/users/default.png")
            {
                await _cloudinaryService.FileDeleteAsync(user.ProfileImageUrl);
            }
            var newImageUrl = await _cloudinaryService.FileCreateAsync(vm.NewImage);
            user.ProfileImageUrl = newImageUrl;
        }

        // Email və Username dəyişmək istəsən əlavə et, amma adətən dəyişilmir

        await _userManager.UpdateAsync(user);
        return RedirectToAction(nameof(Profile));
    }
}