using Microsoft.EntityFrameworkCore;
using WtLab7Music.MinimalApi.Models;

namespace WtLab7Music.MinimalApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Track> Tracks => Set<Track>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var track = modelBuilder.Entity<Track>();
        track.ToTable("Tracks");
        track.Property(x => x.Title).HasMaxLength(80).IsRequired();
        track.Property(x => x.ArtistName).HasMaxLength(80).IsRequired();
        track.Property(x => x.AlbumTitle).HasMaxLength(80).IsRequired();
        track.Property(x => x.Genre).HasMaxLength(40).IsRequired();
        track.Property(x => x.TrackType).HasMaxLength(40).IsRequired();
        track.Property(x => x.CoverImage).HasMaxLength(200).IsRequired();
        track.Ignore(x => x.DurationText);
        track.Ignore(x => x.AvailabilityText);
        // Положительные Id для обычных записей начинаются после seed-данных.
        track.Property(x => x.Id).UseIdentityByDefaultColumn()
            .HasIdentityOptions(startValue: 8);
        track.Property(x => x.CreatedAt).HasDefaultValueSql("now()");
        track.Property(x => x.Description).HasMaxLength(300).HasDefaultValue("").IsRequired();
        track.HasData(
            new Track { Id = 1, Title = "City Lights", ArtistName = "Neon Horizon", AlbumTitle = "City Lights", Genre = "Electronic", DurationSeconds = 214, IsAvailable = true, TrackType = "Обычный трек", ReleaseYear = 2024, CoverImage = "/images/covers/city-lights.svg", Description = "", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Track { Id = 2, Title = "Blue Waves", ArtistName = "Luna Vale", AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 203, IsAvailable = true, TrackType = "Студийная запись", ReleaseYear = 2023, CoverImage = "/images/covers/blue-waves.svg", Description = "", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Track { Id = 3, Title = "Night Drive Live", ArtistName = "Neon Horizon", AlbumTitle = "City Lights", Genre = "Electronic", DurationSeconds = 312, IsAvailable = true, TrackType = "Концертная запись", ReleaseYear = 2025, CoverImage = "/images/covers/night-drive.svg", Description = "", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Track { Id = 4, Title = "Blue Waves Remix", ArtistName = "Luna Vale", AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 226, IsAvailable = true, TrackType = "Ремикс", ReleaseYear = 2025, CoverImage = "/images/covers/blue-waves-remix.svg", Description = "", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Track { Id = 5, Title = "First Light", ArtistName = "The Echoes", AlbumTitle = "First Light", Genre = "Rock", DurationSeconds = 185, IsAvailable = true, TrackType = "Обычный трек", ReleaseYear = 2022, CoverImage = "/images/covers/first-light.svg", Description = "", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Track { Id = 6, Title = "Golden Hour", ArtistName = "Luna Vale", AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 198, IsAvailable = true, TrackType = "Студийная запись", ReleaseYear = 2024, CoverImage = "/images/covers/golden-hour.svg", Description = "", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Track { Id = 7, Title = "Northern Sky", ArtistName = "The Echoes", AlbumTitle = "First Light", Genre = "Rock", DurationSeconds = 275, IsAvailable = false, TrackType = "Концертная запись", ReleaseYear = 2021, CoverImage = "/images/covers/northern-sky.svg", Description = "", CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) });
    }
}
