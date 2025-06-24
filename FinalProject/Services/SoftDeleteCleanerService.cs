using FinalProject.DataAccesLayer;

namespace FinalProject.Services
{
	public class SoftDeleteCleanerService : BackgroundService
	{
		private readonly IServiceProvider _serviceProvider;

		public SoftDeleteCleanerService(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
		}
		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			while (!stoppingToken.IsCancellationRequested)
			{
				using var scope = _serviceProvider.CreateScope();
				var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
				var cloudinary = scope.ServiceProvider.GetRequiredService<CloudinaryService>();

				var thresholdDate = DateTime.UtcNow.AddDays(-30);

				var oldSoftDeletedVideos = await context.Videos
					.Where(v => v.IsDeleted && v.DeletedAt <= thresholdDate)
					.ToListAsync(stoppingToken);

				foreach (var video in oldSoftDeletedVideos)
				{
					if (!string.IsNullOrWhiteSpace(video.VideoUrl))
						await cloudinary.FileDeleteAsync(video.VideoUrl);

					if (!string.IsNullOrWhiteSpace(video.TrailerUrl))
						await cloudinary.FileDeleteAsync(video.TrailerUrl);

					if (!string.IsNullOrWhiteSpace(video.ThumbnailImage))
						await cloudinary.FileDeleteAsync(video.ThumbnailImage);

					context.Videos.Remove(video);
				}

				await context.SaveChangesAsync(stoppingToken);

				await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
			}
		}
	}
}