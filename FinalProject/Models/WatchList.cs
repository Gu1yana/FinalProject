using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class WatchList:BaseEntity
    {
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; } = null!; 
        public ICollection<Video> Videos { get; set; } = new List<Video>();
    }
}