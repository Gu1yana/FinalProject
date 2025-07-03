using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.Services;
using FinalProject.Settings;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;
using System.Security.Claims;
namespace FinalProject.Controllers
{
    public class UserSubscriptionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly StripeSettings _stripeSettings;
        private readonly PaymentService _paymentService;

        public UserSubscriptionController(AppDbContext context, IMapper mapper, IOptions<StripeSettings> stripeSettings, PaymentService paymentService)
        {
            _context = context;
            _mapper = mapper;
            _stripeSettings = stripeSettings.Value;
            _paymentService = paymentService;
        }

        [Authorize]
        public async Task<IActionResult> Payment(int planId, string? returnUrl = null)
        {
            var plan = await _context.SubscriptionPlans.FirstOrDefaultAsync(p => p.Id == planId && !p.IsDeleted);
            if (plan == null) return NotFound();


            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var userSub = new UserSubscription
            {
                AppUserId = userId,
                SubscriptionPlanId = plan.Id,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddDays(plan.DurationInDays),
                IsPaid = false
            };

            _context.UserSubscriptions.Add(userSub);
            await _context.SaveChangesAsync();


            var payment = await _paymentService.CreateAsync(new()
            {
                Amount = plan.Price,
                Description = $"{plan.Name}",
                SubscriptionId = userSub.Id
            });

            var order = payment.Order;

            userSub.PaymentId = order.Id;
            userSub.Token = payment.Token;
            await _context.SaveChangesAsync();

            return Redirect($"{order.HppUrl}?id={order.Id}&password={order.Password}");
        }


        public async Task<IActionResult> CheckPayment(PaymentCheckVM vm)
        {
            var result = await _paymentService.CheckPaymentAsync(vm);

            if (result)
            {
                return Ok("Cibiniz dolu olsun");
            }
            else
            {
                return Ok("Kasif");
            }
        }


        //[Authorize]
        //      public async Task<IActionResult> Payment(int planId, string? returnUrl = null)
        //      {
        //          var plan = await _context.SubscriptionPlans.FirstOrDefaultAsync(p => p.Id == planId && !p.IsDeleted);
        //          if (plan == null) return NotFound();

        //          var vm = _mapper.Map<UserSubscriptionPaymentVM>(plan);
        //          ViewBag.ReturnUrl = returnUrl;
        //          return View(vm);
        //      }
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(UserSubscriptionPaymentVM vm)
        {
            var plan = await _context.SubscriptionPlans.FirstOrDefaultAsync(p => p.Id == vm.PlanId && !p.IsDeleted);
            if (plan == null) return NotFound();

            if (!ModelState.IsValid)
                return View("Payment", vm);

            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;

            var tokenService = new TokenService();
            var tokenOptions = new TokenCreateOptions
            {
                Card = new AnyOf<string, TokenCardOptions>(
                    new TokenCardOptions
                    {
                        Number = vm.CardNumber,
                        ExpMonth = vm.ExpMonth.ToString(),
                        ExpYear = vm.ExpYear.ToString(),
                        Cvc = vm.Cvc
                    }
                )
            };

            try
            {
                var stripeToken = await tokenService.CreateAsync(tokenOptions);

                var chargeService = new ChargeService();
                var charge = await chargeService.CreateAsync(new ChargeCreateOptions
                {
                    Amount = (long)(plan.Price * 100), // Convert to cents
                    Currency = "usd",
                    Description = $"Subscription for {plan.Name}",
                    Source = stripeToken.Id
                });

                if (charge.Status == "succeeded")
                {
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

                    var userSub = new UserSubscription
                    {
                        AppUserId = userId,
                        SubscriptionPlanId = plan.Id,
                        StartDate = DateTime.UtcNow,
                        EndDate = DateTime.UtcNow.AddDays(plan.DurationInDays)
                    };

                    _context.UserSubscriptions.Add(userSub);
                    await _context.SaveChangesAsync();

                    return RedirectToAction("Success");
                }

                ModelState.AddModelError("", "Payment failed. Please try again.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Stripe error: {ex.Message}");
            }

            vm.PlanName = plan.Name;
            vm.Price = plan.Price;
            vm.DurationInDays = plan.DurationInDays;

            return View("Payment", vm);
        }

        [Authorize]
        public IActionResult Success(string? returnUrl = null)
        {
            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return View();
        }
    }
}