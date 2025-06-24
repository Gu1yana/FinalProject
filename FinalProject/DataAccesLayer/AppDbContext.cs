using FinalProject.Interceptors;
using FinalProject.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGeneration.EntityFrameworkCore;

namespace FinalProject.DataAccesLayer
{
    public class AppDbContext : IdentityDbContext
    {
        private readonly BaseAuditableInterceptor _baseAuditableInterceptor;
        public AppDbContext(DbContextOptions<AppDbContext> options, BaseAuditableInterceptor baseAuditableInterceptor)
            : base(options)
        {
            _baseAuditableInterceptor = baseAuditableInterceptor;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Actor>().HasQueryFilter(a => !a.IsDeleted);
            modelBuilder.Entity<Tag>().HasQueryFilter(t => !t.IsDeleted);
            modelBuilder.Entity<Genre>().HasQueryFilter(g => !g.IsDeleted);
            modelBuilder.Entity<Video>().HasQueryFilter(v => !v.IsDeleted);
            modelBuilder.Entity<Comment>().HasQueryFilter(c => !c.IsDeleted);

            modelBuilder.Entity<VideoGenre>().HasQueryFilter(vg => !vg.IsDeleted);
            modelBuilder.Entity<VideoActor>().HasQueryFilter(va => !va.IsDeleted);
            modelBuilder.Entity<VideoTag>().HasQueryFilter(vt => !vt.IsDeleted);



            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(_baseAuditableInterceptor);
            base.OnConfiguring(optionsBuilder);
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
