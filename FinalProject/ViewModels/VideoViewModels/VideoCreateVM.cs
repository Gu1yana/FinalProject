namespace FinalProject.ViewModels
{
    public class VideoCreateVM
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public IFormFile VideoFile { get; set; } = null!;
        public IFormFile TrailerFile { get; set; } = null!;
        public TimeSpan Duraion { get; set; }
        public DateTime ReleaseDate { get; set; }
        public IFormFile ThumbnailImage { get; set; } = null!;
        public double Rating { get; set; }
        public string Language { get; set; } = null!;
        public byte? AgeRestriction { get; set; }
        public bool IsSlider { get; set; }
        public List<int> TagIds { get; set; } = new();
        public List<int> GenreIds { get; set; } = new();
        public List<int> ActorIds { get; set; } = new();
    }
}
