namespace FinalProject.ViewModels
{
    public class ActorCreateVM
    {
        public string FullName { get; set; } = null!;
        public IFormFile ImageFile { get; set; } = null!;
        public string Biography { get; set; } = null!;
    }
}