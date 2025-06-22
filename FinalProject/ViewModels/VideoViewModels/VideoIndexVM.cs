namespace FinalProject.ViewModels
{
	public class VideoIndexVM
	{
		public List<VideoGetVM> TrendingVideos { get; set; } = new();
		public List<VideoGetVM> NewReleases { get; set; } = new();
		public List<VideoGetVM> TopRatedVideos { get; set; } = new();
	}
}