namespace FinalProject.ViewModels
{
    public class ActorUpdateVM:BaseVM
    {
        public string FullName { get; set; } = null!;
        public string Biography { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}