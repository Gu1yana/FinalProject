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
