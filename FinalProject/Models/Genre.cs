using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class Genre: BaseAuditableEntity
    {
        public string Name { get; set; } = null!;
        public ICollection<VideoGenre>? VideoGenres { get; set; }
    }
}