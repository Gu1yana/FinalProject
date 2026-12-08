using Microsoft.AspNetCore.Identity;

namespace FinalProject.Models
{
    public class AppUser:IdentityUser
    {
        public string ProfileImageUrl { get; set; } = "https://res.cloudinary.com/db4jadard/image/upload/v1751994992/deafult-img_qu2uez.webp";
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}