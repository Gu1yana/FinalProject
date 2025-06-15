using FinalProject.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AccountController(UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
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
                UserName = vm.FirstName + vm.LastName,
                Email = vm.Email,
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
            return RedirectToAction(nameof(Login));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM vm, string? ReturnUrl)
        { 
            if (!ModelState.IsValid) return View(vm);

            AppUser? user= await _userManager.FindByEmailAsync(vm.UsernameOrEmail)
            ?? await _userManager.FindByNameAsync(vm.UsernameOrEmail);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or email");
                return View(vm);
            }
            var result = await _signInManager.PasswordSignInAsync(vm.UsernameOrEmail, vm.Password, vm.RememberMe,lockoutOnFailure: true);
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
    }
}
