namespace FinalProject.ViewModels
{
    public class CommentCreateVM
    {
        public double Rating { get; set; }
        public string Text { get; set; } = null!;
        public int VideoId { get; set; }
    }
}
