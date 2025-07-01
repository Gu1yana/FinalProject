using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

public class PricingPlanController : Controller
{

	public readonly AppDbContext _context;
	private readonly IMapper _mapper;

	public PricingPlanController(AppDbContext context, IMapper mapper)
	{
		_context = context;
		_mapper = mapper;
	}

	public async Task<IActionResult> Index()
	{
		var plans = await _context.SubscriptionPlans
								   .Where(p => !p.IsDeleted) // Soft-deleted planlar gəlməsin
								   .ToListAsync();

		var vm = _mapper.Map<List<SubscriptionPlanGetVM>>(plans);
		return View(vm);
	}

	[AllowAnonymous]
	public async Task<IActionResult> Subscribe(int id)
	{
		if (!User.Identity!.IsAuthenticated)
		{
			return RedirectToAction("Login", "Account", new
			{
				returnUrl = Url.Action("Subscribe", "PricingPlan", new { id })
			});
		}

		var plan = await _context.SubscriptionPlans.FindAsync(id);
		if (plan == null) return NotFound();

		return RedirectToAction("Payment", "UserSubscription", new { planId = id });
	}
}