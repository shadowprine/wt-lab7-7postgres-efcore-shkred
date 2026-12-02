using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WtLab7Music.MinimalApi.Migrations
{
    /// <inheritdoc />
    public partial class SeedTracks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tracks",
                columns: new[] { "Id", "AlbumTitle", "ArtistName", "CoverImage", "CreatedAt", "DurationSeconds", "Genre", "IsAvailable", "ReleaseYear", "Title", "TrackType" },
                values: new object[,]
                {
                    { 1, "City Lights", "Neon Horizon", "/images/covers/city-lights.svg", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 214, "Electronic", true, 2024, "City Lights", "Обычный трек" },
                    { 2, "Blue Waves", "Luna Vale", "/images/covers/blue-waves.svg", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 203, "Pop", true, 2023, "Blue Waves", "Студийная запись" },
                    { 3, "City Lights", "Neon Horizon", "/images/covers/night-drive.svg", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 312, "Electronic", true, 2025, "Night Drive Live", "Концертная запись" },
                    { 4, "Blue Waves", "Luna Vale", "/images/covers/blue-waves-remix.svg", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 226, "Pop", true, 2025, "Blue Waves Remix", "Ремикс" },
                    { 5, "First Light", "The Echoes", "/images/covers/first-light.svg", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 185, "Rock", true, 2022, "First Light", "Обычный трек" },
                    { 6, "Blue Waves", "Luna Vale", "/images/covers/golden-hour.svg", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 198, "Pop", true, 2024, "Golden Hour", "Студийная запись" },
                    { 7, "First Light", "The Echoes", "/images/covers/northern-sky.svg", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 275, "Rock", false, 2021, "Northern Sky", "Концертная запись" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Tracks",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
