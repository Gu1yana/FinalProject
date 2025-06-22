using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers
{
    public class GenresController : Controller
    {
        public readonly AppDbContext _context;
        public readonly IMapper _mapper;
        public GenresController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IActionResult> Index()
        {
            var genres = await _context.Genres.ToListAsync();
            var vm = _mapper.Map<List<GenreGetVM>>(genres);
            HomeVM homevm = new()
            {
                Genres = vm
            };
            return View(homevm);
        }
    }
}