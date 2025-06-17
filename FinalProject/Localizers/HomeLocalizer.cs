using Microsoft.Extensions.Localization;

namespace FinalProject.Localizers
{
    public class HomeLocalizer
    {
        private readonly IStringLocalizer _localizer;
        public HomeLocalizer(IStringLocalizerFactory factory)
        {
            _localizer = factory.Create("Home", "FinalProject");
        }

        public string GetValue(string key)
        {
            return _localizer.GetString(key);
        }
    }
}
