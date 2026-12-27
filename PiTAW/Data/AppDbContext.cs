using Microsoft.EntityFrameworkCore;
using PiTAW.Core.Domain;

namespace PiTAW.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<MediaItem> MediaItems => Set<MediaItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Movies and series share one table, the Discriminator column stores the type
        modelBuilder.Entity<Movie>();
        modelBuilder.Entity<Series>();

        // Save enums as text, so the database is readable
        modelBuilder.Entity<MediaItem>().Property(item => item.Genre).HasConversion<string>();
        modelBuilder.Entity<MediaItem>().Property(item => item.Status).HasConversion<string>();
    }
}
