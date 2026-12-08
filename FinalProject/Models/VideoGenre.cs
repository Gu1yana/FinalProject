using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class VideoGenre: BaseEntity
    {
        public int VideoId { get; set; }
        public Video Video { get; set; } = null!;
        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
    }
}