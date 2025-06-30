using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SubscriptionPlanController : Controller
{


    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public SubscriptionPlanController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // GET: Index
    public async Task<IActionResult> Index()
    {
        var plans = await _context.SubscriptionPlans.Where(x=>!x.IsDeleted).ToListAsync();
        var vm = _mapper.Map<List<SubscriptionPlanGetVM>>(plans);
        return View(vm);
    }

    // GET: Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubscriptionPlanCreateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var plan = _mapper.Map<SubscriptionPlan>(vm);
        _context.SubscriptionPlans.Add(plan);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Update
    public async Task<IActionResult> Update(int id)
    {
        var plan = await _context.SubscriptionPlans.FindAsync(id);
        if (plan == null) return NotFound();

        var vm = _mapper.Map<SubscriptionPlanUpdateVM>(plan);
        return View(vm);
    }

    // POST: Update
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(SubscriptionPlanUpdateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var plan = await _context.SubscriptionPlans.FindAsync(vm.Id);
        if (plan == null) return NotFound();

        _mapper.Map(vm, plan);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Detail
    public async Task<IActionResult> Detail(int id)
    {
        var plan = await _context.SubscriptionPlans.FindAsync(id);
        if (plan == null) return NotFound();

        var vm = _mapper.Map<SubscriptionPlanGetVM>(plan);
        return View(vm);
    }

    // GET: Delete
    public async Task<IActionResult> Delete(int id)
    {
        var plan = await _context.SubscriptionPlans.FindAsync(id);
        if (plan == null) return NotFound();


        plan.IsDeleted = true;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}