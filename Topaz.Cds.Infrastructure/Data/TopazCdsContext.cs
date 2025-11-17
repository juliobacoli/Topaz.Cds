using Microsoft.EntityFrameworkCore;
using Topaz.Cds.Domain.Entities;

namespace Topaz.Cds.Infrastructure.Data;

public class TopazCdsContext(DbContextOptions<TopazCdsContext> options) : DbContext(options)
{
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Cd> Cds => Set<Cd>();
    public DbSet<Track> Tracks => Set<Track>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Artist
        modelBuilder.Entity<Artist>(e =>
        {
            e.ToTable("Artist");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.HasIndex(x => x.Name);
        });

        // Genre
        modelBuilder.Entity<Genre>(e =>
        {
            e.ToTable("Genre");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.HasIndex(x => x.Name);
        });

        // Cd
        modelBuilder.Entity<Cd>(e =>
        {
            e.ToTable("Cd");
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).IsRequired().HasMaxLength(200);
            e.Property(x => x.CreatedAt).IsRequired();

            e.HasOne(x => x.Artist)
             .WithMany(a => a.Cds)
             .HasForeignKey(x => x.ArtistId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Genre)
             .WithMany(g => g.Cds)
             .HasForeignKey(x => x.GenreId)
             .OnDelete(DeleteBehavior.Restrict);

            // rel. com Track (FK = Guid)
            e.HasMany(x => x.Tracks)
             .WithOne(t => t.Cd)
             .HasForeignKey(t => t.CdId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => x.Title);
            e.HasIndex(x => new { x.ArtistId, x.GenreId });
        });


        // Track
        modelBuilder.Entity<Track>(e =>
        {
            e.ToTable("Track");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.Property(x => x.DurationSeconds).IsRequired();

            e.HasOne(t => t.Cd)
             .WithMany(c => c.Tracks)
             .HasForeignKey(t => t.CdId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(x => x.Name);
        });
    }
}
