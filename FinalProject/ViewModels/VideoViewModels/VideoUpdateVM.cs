namespace FinalProject.ViewModels
{
    public class VideoUpdateVM:BaseVM
    {
        public string? Title { get; set; } 
        public string? Description { get; set; }
        public IFormFile? VideoFile { get; set; }
        public IFormFile? TrailerFile { get; set; }
        public IFormFile? ThumbnailImageFile { get; set; }
        public string? CurrentVideoUrl { get; set; }
        public string? CurrentTrailerUrl { get; set; }
        public string? CurrentThumbnailImage { get; set; }
        public TimeSpan? Duration { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? Language { get; set; } 
        public byte? AgeRestriction { get; set; }
        public bool? IsSlider { get; set; }
        public List<int> TagIds { get; set; } = new();
        public List<int> GenreIds { get; set; } = new(); 
        public List<int> ActorIds { get; set; } = new();
    }
}
