using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class Tag:BaseEntity
    {
        public string Name { get; set; } = null!;
        public ICollection<VideoTag> VideoTags { get; set; } = new List<VideoTag>();
    }
}
