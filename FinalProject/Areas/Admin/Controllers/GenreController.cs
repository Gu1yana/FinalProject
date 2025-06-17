using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace FinalProject.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class GenreController : Controller
{
	private readonly AppDbContext _context;
	private readonly IMapper _mapper;
	public GenreController(AppDbContext context, IMapper mapper)
	{
		_context = context;
		_mapper = mapper;
	}
	public async Task<IActionResult> Index()
	{
		var genres = await _context.Genres.Include(g=>g.VideoGenres).ToListAsync();
		var vms = _mapper.Map<List<GenreGetVM>>(genres);
		return View(vms);
	}
	public IActionResult Create()
	{
		return View();
	}
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(GenreCreateVM model)
	{
		if (!ModelState.IsValid) return View(model);

		var genre = _mapper.Map<Genre>(model);
		await _context.Genres.AddAsync(genre);
		await _context.SaveChangesAsync();

		return RedirectToAction(nameof(Index)); 
	}
	public async Task<IActionResult> Update(int id)
	{
		var genre = await _context.Genres.FirstOrDefaultAsync(g=>g.Id==id);
		if (genre == null) return NotFound();
		var model = _mapper.Map<GenreUpdateVM>(genre);
		return View(model);
	}
	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Update(GenreUpdateVM model)
	{
		if (!ModelState.IsValid) return View(model);

		var existGenre = await _context.Genres
			.Include(g => g.VideoGenres)
			.FirstOrDefaultAsync(g => g.Id == model.Id);

		if (existGenre is null) return NotFound();

		 _mapper.Map(model, existGenre);

		_context.Genres.Update(existGenre);
		await _context.SaveChangesAsync();

		return RedirectToAction(nameof(Index));
	}
	public async Task<IActionResult> Delete(int id)
	{
		var genre = await _context.Genres
			.Include(g=>g.VideoGenres)
			.FirstOrDefaultAsync(g => g.Id == id);
		if (genre is null) return NotFound();
		var vm = _mapper.Map<GenreGetVM>(genre);
		return View(vm);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Delete(GenreGetVM vm)
	{
		var genre = await _context.Genres
			.Include(g => g.VideoGenres)
			.FirstOrDefaultAsync(g => g.Id == vm.Id);

		if (genre is null) return NotFound();

		_context.Genres.Remove(genre);
		await _context.SaveChangesAsync();

		return RedirectToAction(nameof(Index));
	}
}