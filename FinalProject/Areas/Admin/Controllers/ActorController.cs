using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.Helpers;
using FinalProject.Services;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace FinalProject.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = ("Admin"))]
public class ActorController : Controller
{
	public readonly AppDbContext _context;
	public readonly IMapper _mapper;

	public readonly CloudinaryService _cloudinaryService;
	public ActorController(AppDbContext context, IMapper mapper, CloudinaryService cloudinaryService)
	{
		_context = context;
		_mapper = mapper;
		_cloudinaryService = cloudinaryService;
	}
	public async Task<IActionResult> Index()
	{
		var actors = await _context.Actors.ToListAsync();
		var vm = _mapper.Map<List<ActorGetVM>>(actors);
		return View(vm);
	}
	public IActionResult Create()
	{
		return View();
	}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ActorCreateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        if (vm.ImageFile == null)
        {
            ModelState.AddModelError("ImageFile", "Image file is required.");
            return View(vm);
        }

        if (!vm.ImageFile.CheckSize(2))
        {
            ModelState.AddModelError("ImageFile", "Image size must be at most 2Mb.");
            return View(vm);
        }
        if (!vm.ImageFile.CheckType("image"))
        {
            ModelState.AddModelError("ImageFile", "Only image files are allowed.");
            return View(vm);
        }
        var imageUrl = await _cloudinaryService.FileCreateAsync(vm.ImageFile);

        var actor = _mapper.Map<Actor>(vm);
        actor.ImageUrl = imageUrl;

        await _context.Actors.AddAsync(actor);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
	{
		var actor = await _context.Actors.FirstOrDefaultAsync(x => x.Id == id);
		if (actor is null) return NotFound();

		var vm = _mapper.Map<ActorUpdateVM>(actor);
		return View(vm);
	}
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Update(ActorUpdateVM vm, int id)
	{
        if (!ModelState.IsValid) return NotFound();

        var actor = await _context.Actors.FirstOrDefaultAsync(x => x.Id == id);

		if (actor is null) return NotFound();

        if (vm.ImageFile is not null)
		{
			if (!vm.ImageFile.CheckSize(2))
			{
				ModelState.AddModelError("ImageFile", "Image size must be at most 2MB.");
				return View(vm);
			}
			if (!vm.ImageFile.CheckType("image"))
			{
				ModelState.AddModelError("ImageFile", "Only image files are allowed.");
				return View(vm);
			}
            actor.ImageUrl = await _cloudinaryService.FileCreateAsync(vm.ImageFile);

        }
        actor.FullName = vm.FullName;
        actor.Biography = vm.Biography;

		await _context.SaveChangesAsync();

		return RedirectToAction(nameof(Index));
	}
	public async Task<IActionResult> Delete(int id)
	{
		var actor = await _context.Actors.FirstOrDefaultAsync(x => x.Id == id);
		if (actor is null) return NotFound();

		actor.IsDeleted = true;

		await _context.SaveChangesAsync();

		return RedirectToAction(nameof(Index));
	}
	public async Task<IActionResult> Detail (int id)
	{
		var actor = await _context.Actors.FirstOrDefaultAsync(x => x.Id == id);
		if (actor is null) return NotFound();
		var vm = _mapper.Map<ActorDetailVM>(actor);
		return View(vm);
	}
}