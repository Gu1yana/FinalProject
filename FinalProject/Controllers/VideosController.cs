using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Controllers;

public class VideosController : Controller
{
    public readonly AppDbContext _context;
    public readonly IMapper _mapper;
    public VideosController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

	public async Task<IActionResult> Index()
	{
		var trending = await _context.Videos
			.OrderByDescending(v => v.ViewCount)
			.Take(10)
			.ToListAsync();

		var newReleases = await _context.Videos
			.OrderByDescending(v => v.ReleaseDate)
			.Take(10)
			.ToListAsync();

		var topRated = await _context.Videos
			.OrderByDescending(v => v.Rating)
			.Take(10)
			.ToListAsync();

		var vm = new VideoIndexVM
		{
			TrendingVideos = _mapper.Map<List<VideoGetVM>>(trending),
			NewReleases = _mapper.Map<List<VideoGetVM>>(newReleases),
			TopRatedVideos = _mapper.Map<List<VideoGetVM>>(topRated)
		};

		return View(vm);
	}
    public async Task<IActionResult> Detail(int id)
    {
		var video = await _context.Videos
			.Include(x => x.VideoActors).ThenInclude(x => x.Actor)
			.Include(x => x.VideoTags).ThenInclude(x => x.Tag)
			.Include(x => x.VideoGenres).ThenInclude(x => x.Genre)
			.Include(x=>x.Comments)
			.FirstOrDefaultAsync(x => x.Id == id);

		if (video is null) return NotFound();

		var vm = _mapper.Map<VideoDetailVM>(video);
		return View(vm);
	}
}