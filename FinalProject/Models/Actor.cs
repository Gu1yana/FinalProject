using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class Actor:BaseAuditableEntity
    {
        public string FullName { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public string Biography { get; set; } = null!;
        public ICollection<VideoActor>? VideoActor { get; set; }
    }
}