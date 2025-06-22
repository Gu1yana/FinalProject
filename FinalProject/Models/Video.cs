using FinalProject.Models.Common;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.Security.Cryptography.Xml;

namespace FinalProject.Models;
public class Video : BaseAuditableEntity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public TimeSpan Duration { get; set; }
    public DateTime ReleaseDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public string VideoUrl { get; set; } = null!;
    public string? TrailerUrl { get; set; }
    public bool IsSlider { get; set; }
    public string ThumbnailImage { get; set; } = null!;
    public double Rating { get; set; }
    public int ViewCount { get; set; } = 0;
    public string Language { get; set; } = null!;
    public byte? AgeRestriction { get; set; }
    public ICollection<VideoWatchList> VideoWatchLists { get; set; } = new List<VideoWatchList>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<VideoActor> VideoActors { get; set; } = new List<VideoActor>();
    public ICollection<VideoTag> VideoTags { get; set; } = new List<VideoTag>();
    public ICollection<VideoGenre> VideoGenres { get; set; } = new List<VideoGenre>();
}