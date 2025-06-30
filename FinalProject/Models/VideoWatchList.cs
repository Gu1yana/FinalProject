using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class VideoWatchList:BaseEntity
    {
        public int WatchListId { get; set; }
        public WatchList WatchList { get; set; } = null!;
        public int VideoId { get; set; }
        public Video? Video { get; set; } = null!;
    }
}
