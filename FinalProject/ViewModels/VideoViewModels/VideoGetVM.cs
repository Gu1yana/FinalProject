namespace FinalProject.ViewModels
{
    public class VideoGetVM:BaseVM
    {
        public string Title { get; set; } = null!;
        public string ThumbnailImage { get; set; } = null!;
        public TimeSpan Duration { get; set; }
        public DateTime ReleaseDate { get; set; }
        public double Rating { get; set; }
        public int ViewCount { get; set; } = 0;
        public List<string> Tags { get; set; } = new();
        public List<string> Actors { get; set; } = new();
        public List<string> Genres { get; set; } = new();
        public bool IsDeleted { get; set; }
        public bool IsSlider { get; set; }
        public string? Description { get; set; }
        public string? TrailerUrl { get; set; }
        public byte? AgeRestriction { get; set; }
    }
}