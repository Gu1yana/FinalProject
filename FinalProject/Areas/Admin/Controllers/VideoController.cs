using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class VideoController(
    AppDbContext _context,
    IMapper _mapper) : Controller
{
    public async Task<IActionResult> Index()
    {
        var videos = await _context.Videos.ToListAsync();
        var vms = _mapper.Map<List<VideoGetVM>>(videos);
        return View(vms);
    }
}