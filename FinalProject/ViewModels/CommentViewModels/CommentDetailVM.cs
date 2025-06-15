namespace FinalProject.ViewModels
{
    public class CommentDetailVM:BaseVM
    {
        public string Fullname { get; set; } = null!;
        public string Text { get; set; } = null!;
        public double Rating { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
