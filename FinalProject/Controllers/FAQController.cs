using AutoMapper;
using FinalProject.DataAccesLayer;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

public class FAQController : Controller
{
    public readonly AppDbContext _context;
    public readonly IMapper _mapper;

    public FAQController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public IActionResult Index()
    {
        return View();
    }
}
