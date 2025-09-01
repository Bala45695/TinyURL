using Microsoft.EntityFrameworkCore;
using YourApp.Models;

namespace YourApp.Data
{
    public class TinyUrlDbContext : DbContext
    {
        public TinyUrlDbContext(DbContextOptions<TinyUrlDbContext> options) : base(options) { }

        public DbSet<TinyUrl> TinyUrls => Set<TinyUrl>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<TinyUrl>()
             .HasIndex(x => x.ShortCode).IsUnique();

            b.Entity<TinyUrl>()
             .HasIndex(x => x.OriginalUrl);

            b.Entity<TinyUrl>()
             .HasIndex(x => new { x.IsPrivate, x.IsActive });

            b.Entity<TinyUrl>()
             .HasIndex(x => x.CreatedAt);

            b.Entity<TinyUrl>()
             .Property(x => x.CreatedAt)
             .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
