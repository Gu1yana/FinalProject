using FinalProject.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGeneration.EntityFrameworkCore;

namespace FinalProject.DataAccesLayer
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> option) : base(option) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
        public required DbSet<Video> Videos { get; set; }
        public required DbSet<Actor> Actors { get; set; }
        public required DbSet<Comment> Comments { get; set; }
        public required DbSet<Genre> Genres { get; set; }
        public required DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public required DbSet<UserSubscription> UserSubscriptions { get; set; }
        public required DbSet<Tag> Tags { get; set; }
        public required DbSet<VideoActor> VideoActors { get; set; }
        public required DbSet<VideoTag> VideoTags { get; set; }
        public required DbSet<VideoGenre> VideoGenres { get; set; }
        public required DbSet<VideoWatchList> VideoWatchLists { get; set; }
        public required DbSet<WatchList> WatchLists { get; set; }
    }
}
