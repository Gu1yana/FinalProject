using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class VideoTag:BaseEntity   
    {
        public int VideoId { get; set; }
        public Video Video { get; set; } = null!;
        public int TagId { get; set; }
        public Tag Tag { get; set; } = null!;
    }
}