using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class TagController : Controller
{
    public readonly AppDbContext _context;
    public readonly IMapper _mapper;
    public TagController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<IActionResult> Index()
    {
        var tags = await _context.Tags.ToListAsync();

        var vmt = _mapper.Map<List<TagGetVM>>(tags);
        return View(vmt);
    }
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TagCreateVM vm)
    {
        if (!ModelState.IsValid) return NotFound();

        var tag = _mapper.Map<Tag>(vm);
        await _context.Tags.AddAsync(tag);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Update(int id)
    {
        var tag = await _context.Tags.FindAsync(id);
        if (tag is null) return NotFound();
        var vm = _mapper.Map<TagUpdateVM>(tag);
        return View(vm);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, TagUpdateVM vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var tag = await _context.Tags.FindAsync(id);
        if (tag is null) return BadRequest();

        _mapper.Map(vm,tag);
        _context.Tags.Update(tag);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var tag = await _context.Tags.FindAsync(id);
        if (tag is null) return NotFound();

        tag.IsDeleted = true;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Restore(int id)
    {
        var tag = await _context.Tags.FirstOrDefaultAsync(t => t.Id == id);
        if (tag == null) return NotFound();

        tag.IsDeleted = false;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}