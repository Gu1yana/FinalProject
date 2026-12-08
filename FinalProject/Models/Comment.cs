using FinalProject.Models.Common;
namespace FinalProject.Models
{
    public class Comment:BaseAuditableEntity
    {
        public double Rating { get; set; }
        public string Text { get; set; } = null!;
        public Video Video { get; set; } = null!;
        public int VideoId { get; set; }
        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
		public int? ParentCommentId { get; set; }
		public Comment? ParentComment { get; set; }
		public ICollection<Comment> Replies { get; set; } = new List<Comment>();
	}
}