using Microsoft.Extensions.Primitives;

namespace FinalProject.ViewModels
{
    public class CommentGetVM:BaseVM
    {
        public string Text { get; set; } = null!;
        public double Rating { get; set; }
        public DateTime CreatedAt { get; set; }
        public string FullName { get; set; } = null!;
    }
}
