namespace FinalProject.ViewModels
{
    public class VideoDetailVM:BaseVM
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string VideoUrl { get; set; } = null!;
        public string TrailerUrl { get; set; } = null!;
        public string ThumbnailImage { get; set; } = null!;
        public TimeSpan Duration { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Language { get; set; } = null!;
        public byte? AgeRestriction { get; set; }
        public double Rating { get; set; }
        public int ViewCount { get; set; }
        public bool IsSlider { get; set; }
        public List<string> Genres { get; set; } = new();
        public List<string> Tags { get; set; } = new();
        public List<ActorDetailVM> Actors { get; set; } = new();
		public List<CommentGetVM> Comments { get; set; } = new(); 
		public AddCommentVM AddComment { get; set; } = new AddCommentVM();

	}
}