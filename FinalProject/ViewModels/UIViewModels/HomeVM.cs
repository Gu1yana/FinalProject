namespace FinalProject.ViewModels
{
    public class HomeVM
    {
        public List<GenreGetVM> Genres { get; set; }
        public List<TagGetVM> Tags { get; set; }
		public List<VideoGetVM> TrendingVideos { get; set; }
		public List<VideoGetVM> NewReleases { get; set; }
		public List<VideoGetVM> TopRatedVideos { get; set; }
        public List<VideoGetVM> UpcomingVideos { get; set; }
        public List<VideoGetVM> SliderVideos { get; set; }
        public List<VideoGetVM> SuggestedVideos { get; set; }

    }
}