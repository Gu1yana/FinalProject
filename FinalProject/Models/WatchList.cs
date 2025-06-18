using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class WatchList:BaseEntity
    {
        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!; 
        public ICollection<VideoWatchList> VideoWatchLists { get; set; } = new List<VideoWatchList>();
    }
}