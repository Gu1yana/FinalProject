using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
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
}
