using FinalProject.Models.Common;

namespace FinalProject.Models
{
    public class VideoActor: BaseAuditableEntity
    {
        public int VideoId { get; set; }
        public Video Video { get; set; } = null!;
        public int ActorId { get; set;}
        public Actor Actor { get; set; } = null!;
        public string RoleName { get; set; } = null!;
    }
}