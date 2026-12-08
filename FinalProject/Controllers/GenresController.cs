using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;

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
            return View(vm);
        }

        public async Task<IActionResult> Videos(int id)
        {
            var genre = await _context.Genres
                .Include(g => g.VideoGenres)
                .ThenInclude(vg => vg.Video)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (genre == null) return NotFound();

            // Sadece silinməyən videoları filtrlə
            var videos = genre.VideoGenres
                .Where(vg => !vg.Video.IsDeleted)
                .Select(vg => vg.Video)
                .ToList();

            var videosVm = _mapper.Map<List<VideoGetVM>>(videos);

            ViewBag.GenreName = genre.Name;
            return View(videosVm);
        }
    }
}