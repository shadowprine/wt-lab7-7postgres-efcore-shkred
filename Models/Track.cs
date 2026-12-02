namespace WtLab7Music.MinimalApi.Models;

// Основная сущность предметной области «Музыкальный сервис / медиатека».
// Исходная модель WT-6; вычисляемые свойства не сохраняются в БД.
public class Track
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ArtistName { get; set; } = string.Empty;
    public string AlbumTitle { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
    public bool IsAvailable { get; set; } = true;
    public string TrackType { get; set; } = "Обычный трек";
    public int ReleaseYear { get; set; }
    public string CoverImage { get; set; } = "/images/covers/default.svg";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string Description { get; set; } = string.Empty;

    public string DurationText => $"{DurationSeconds / 60}:{DurationSeconds % 60:00}";
    public string AvailabilityText => IsAvailable ? "Доступен" : "Скрыт";
}
