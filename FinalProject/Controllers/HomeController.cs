using AutoMapper;
using FinalProject.DataAccesLayer;
using FinalProject.Services;
using FinalProject.ViewModels;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace FinalProject.Controllers
{
	public class HomeController : Controller
	{
		public readonly AppDbContext _context;
		public readonly IMapper _mapper;
		private readonly PaymentService _paymentService;
		public HomeController(AppDbContext context, IMapper mapper, PaymentService paymentService)
		{
			_context = context;
			_mapper = mapper;
			_paymentService = paymentService;
		}

		public async Task<IActionResult> Index()
		{
			var sliderVideos = await _context.Videos
	   .Include(v => v.VideoActors).ThenInclude(va => va.Actor)
	   .Include(v => v.VideoTags).ThenInclude(vt => vt.Tag)
	   .Include(v => v.VideoGenres).ThenInclude(vg => vg.Genre)
	   .Where(v => v.IsSlider)
	   .OrderByDescending(v => v.ReleaseDate)
	   .ToListAsync();

			var trending = await _context.Videos
				.Include(v => v.VideoActors).ThenInclude(va => va.Actor)
				.Include(v => v.VideoTags).ThenInclude(vt => vt.Tag)
				.Include(v => v.VideoGenres).ThenInclude(vg => vg.Genre)
				.OrderByDescending(v => v.ViewCount)
				.Take(10)
				.ToListAsync();

			var newReleases = await _context.Videos
				.Include(v => v.VideoActors).ThenInclude(va => va.Actor)
				.Include(v => v.VideoTags).ThenInclude(vt => vt.Tag)
				.Include(v => v.VideoGenres).ThenInclude(vg => vg.Genre)
				.OrderByDescending(v => v.ReleaseDate)
				.Take(10)
				.ToListAsync();

			var topRated = await _context.Videos
				.Include(v => v.VideoActors).ThenInclude(va => va.Actor)
				.Include(v => v.VideoTags).ThenInclude(vt => vt.Tag)
				.Include(v => v.VideoGenres).ThenInclude(vg => vg.Genre)
				.OrderByDescending(v => v.Rating)
				.Take(10)
				.ToListAsync();

            var suggestedVideos = await _context.Videos
				.OrderByDescending(v => v.ViewCount)
				.Take(10)
				.ToListAsync();


            var upcomingVideos = await _context.Videos
				.Include(v => v.VideoActors).ThenInclude(va => va.Actor)
				.Include(v => v.VideoTags).ThenInclude(vt => vt.Tag)
				.Include(v => v.VideoGenres).ThenInclude(vg => vg.Genre)
				.Where(v => v.ReleaseDate > DateTime.Now)
				.OrderBy(v => v.ReleaseDate)
				.Take(10)
				.ToListAsync();
			var tags = await _context.Tags.ToListAsync();
			var genres = await _context.Genres.ToListAsync();

			var vm = new HomeVM
			{
				SliderVideos = _mapper.Map<List<VideoGetVM>>(sliderVideos),
				TrendingVideos = _mapper.Map<List<VideoGetVM>>(trending),
				NewReleases = _mapper.Map<List<VideoGetVM>>(newReleases),
				TopRatedVideos = _mapper.Map<List<VideoGetVM>>(topRated),
				UpcomingVideos = _mapper.Map<List<VideoGetVM>>(upcomingVideos),
				Tags = _mapper.Map<List<TagGetVM>>(tags),
				SuggestedVideos=_mapper.Map<List<VideoGetVM>>(suggestedVideos),
				Genres = _mapper.Map<List<GenreGetVM>>(genres)
			};

			return View(vm);
		}


		public IActionResult SelectCulture(string culture = "az")
		{
			Console.WriteLine("Selected lang " + culture);

			if (culture != "az" && culture != "en" && culture != "ru")
				culture = "az";

			if (!string.IsNullOrEmpty(culture))
			{
				Response.Cookies.Append(
					CookieRequestCultureProvider.DefaultCookieName,
					CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
					new CookieOptions { Expires = DateTime.UtcNow.AddYears(1) }
				);
			}

			string returnUrl = Request.Headers["Referer"].ToString();

			if (string.IsNullOrEmpty(returnUrl))
				returnUrl = Url.Action("Index", "Home"); // fallback URL

			return Redirect(returnUrl);
		}

		public async Task<IActionResult> Test()
		{
			var payment = await _paymentService.CreateAsync(new()
			{
				Amount = 200,
				Description = "Kino odenisi"
			});


			var order = payment.Order;

			return Redirect($"{order.HppUrl}?id={order.Id}&password={order.Password}");
		}

	}
}
