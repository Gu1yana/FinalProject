using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace FinalProject.Controllers
{
	public class HomeController : Controller
	{
		public IActionResult Index()
		{
			return View();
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

    }
}
