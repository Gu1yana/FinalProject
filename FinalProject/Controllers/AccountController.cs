using AutoMapper;
using FinalProject.Services;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Collections.Concurrent;

namespace FinalProject.Controllers
{
	public class AccountController : Controller
	{
		private readonly UserManager<AppUser> _userManager;
		private readonly SignInManager<AppUser> _signInManager;
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly IMapper _mapper;
		private readonly CloudinaryService _cloudinaryService;
		private readonly IEmailSender _emailSender;
		private readonly IAccountService _accountService;
        // E-poçta kod göndərmə üçün sadə yaddaş (production üçün cache və ya db olmalıdır)
        private static ConcurrentDictionary<string, (string Code, DateTime Expire)> _resetCodes = new();

        public AccountController(UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            IMapper mapper,
            CloudinaryService cloudinaryService,
            IEmailSender emailSender,
            IAccountService accountService )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _mapper = mapper;
            _cloudinaryService = cloudinaryService;
            _emailSender = emailSender;
            _accountService = accountService;
        }

        public IActionResult Login() => View();
		public IActionResult Register() => View();

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Register(RegisterVM vm)
		{
			if (!ModelState.IsValid) return View(vm);

			AppUser user = new()
			{
				UserName = vm.Username,
				Email = vm.Email,
				FirstName = vm.FirstName,
				LastName = vm.LastName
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
				user = await _userManager.FindByEmailAsync(vm.UsernameOrEmail);
			else
				user = await _userManager.FindByNameAsync(vm.UsernameOrEmail);

			if (user == null)
			{
				ModelState.AddModelError(string.Empty, "Incorrect email/username or password.");
				return View(vm);
			}
			var result = await _signInManager.PasswordSignInAsync(user.UserName, vm.Password, vm.RememberMe, lockoutOnFailure: true);
			if (!result.Succeeded)
			{
				if (result.IsLockedOut)
					ModelState.AddModelError(string.Empty, "Your account has been temporarily locked. Please try again later");
				else if (result.IsNotAllowed)
					ModelState.AddModelError(string.Empty, "You are not allowed to log in. Please verify your email.");
				else
					ModelState.AddModelError(string.Empty, "Incorrect email/username or password.");
				return View(vm);
			}
			if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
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

            await _userManager.UpdateAsync(user);

            if (RouteData.Values["area"]?.ToString() == "Admin")
            {
                return RedirectToAction("Profile", "Dashboard", new { area = "Admin" });
            }
            else
            {
                return RedirectToAction(nameof(Profile));
            }
        }

		// ========== Change Password ==========
		[Authorize]
		[HttpGet]
		public IActionResult ChangePassword() => View();

		[Authorize]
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
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Belə bir istifadəçi yoxdur.");
                return View(model);
            }

            var code = GenerateRandomCode(6);
            _resetCodes[model.Email] = (code, DateTime.UtcNow.AddMinutes(15));
            await _emailSender.SendEmailAsync(model.Email, "Şifrə sıfırlama kodu", $"Sizin kodunuz: {code}");

            TempData["Email"] = model.Email;
            return RedirectToAction("VerifyResetCode");
        }

        [HttpGet]
        public IActionResult VerifyResetCode()
        {
            var email = TempData["Email"] as string;
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("ForgotPassword");

            return View(new VerifyResetCodeVM { Email = email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyResetCode(VerifyResetCodeVM model)
        {
            if (!ModelState.IsValid) return View(model);

            if (!_resetCodes.TryGetValue(model.Email, out var val) || val.Code != model.Code || val.Expire < DateTime.UtcNow)
            {
                ModelState.AddModelError("Code", "Kod düzgün deyil və ya vaxtı keçib.");
                return View(model);
            }

            if (model.NewPassword != model.RepeatNewPassword)
            {
                ModelState.AddModelError("RepeatNewPassword", "Parollar uyğun deyil.");
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "İstifadəçi tapılmadı.");
                return View(model);
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

            if (result.Succeeded)
            {
                _resetCodes.TryRemove(model.Email, out _);
                TempData["Success"] = "Parol uğurla dəyişdirildi!";
                return RedirectToAction("Login");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model);
        }

        private static string GenerateRandomCode(int length = 6)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}