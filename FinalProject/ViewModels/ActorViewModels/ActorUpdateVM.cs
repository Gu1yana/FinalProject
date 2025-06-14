namespace FinalProject.ViewModels
{
    public class ActorUpdateVM:BaseVM
    {
        public string FullName { get; set; } = null!;
        public string Biography { get; set; } = null!;
        public IFormFile? ImageFile { get; set; }
    }
}
