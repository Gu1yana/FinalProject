namespace FinalProject.ViewModels
{
    public class ActorGetVM:BaseVM
    {
        public string FullName { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public bool IsDeleted { get; set; }
    }
}