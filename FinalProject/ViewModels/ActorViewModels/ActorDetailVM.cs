namespace FinalProject.ViewModels
{
    public class ActorDetailVM:BaseVM
    {
        public string FullName { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public string Biography { get; set; } = null!;
        public string? RoleName { get; set; }
    }
}