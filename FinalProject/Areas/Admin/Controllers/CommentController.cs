using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles =("Admin"))]
public class CommentController : Controller
{
    public readonly AppDbContext _context;
    public readonly IMapper _mapper;
    public CommentController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<IActionResult> Index()
    {
        var comments = await _context.Comments.ToListAsync();
        var vm = _mapper.Map<List<CommentGetVM>>(comments);
        return View(vm);
    }

}
