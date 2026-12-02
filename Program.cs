using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using WtLab7Music.MinimalApi.Data;
using WtLab7Music.MinimalApi.Models;

var builder = WebApplication.CreateBuilder(args);
var connectionString = DatabaseConfiguration.GetConnectionString(builder.Configuration);
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "Music Library API", Version = "v1",
    Description = "WT-7 | PostgreSQL + Entity Framework Core"
}));
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    app.Logger.LogInformation("Checking PostgreSQL migrations...");
    await db.Database.MigrateAsync();
    app.Logger.LogInformation("PostgreSQL migrations applied; API ready.");
}

app.UseSwagger(options => options.RouteTemplate = "openapi/{documentName}.json");
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Music Library API v1"));
app.MapGet("/", () => Results.Text("Minimal API работает! PostgreSQL + EF Core", "text/plain; charset=utf-8"));
app.MapGet("/api/info", () => Results.Ok(new
{
    Application = "Music Library API", Technology = "ASP.NET Core Minimal API",
    Database = "PostgreSQL", ORM = "Entity Framework Core", Version = "1.1", Variant = 13
}));

var tracks = app.MapGroup("/api/tracks").WithTags("Tracks");
tracks.MapGet("/", async (string? search, AppDbContext db) =>
    Results.Ok(await Search(db, search).OrderBy(x => x.Id).ToListAsync()))
    .Produces<List<Track>>();
tracks.MapGet("/search", async (string? search, AppDbContext db) =>
    Results.Ok(await Search(db, search).OrderBy(x => x.Id).ToListAsync()))
    .Produces<List<Track>>();
tracks.MapGet("/{id:int}", async Task<IResult> (int id, AppDbContext db) =>
{
    var track = await db.Tracks.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    return track is null ? Results.NotFound() : Results.Ok(track);
}).Produces<Track>().Produces(404);

tracks.MapPost("/", async Task<IResult> (TrackInputModel input, AppDbContext db) =>
{
    var errors = Validate(input);
    if (errors.Count != 0) return Results.ValidationProblem(errors);
    var track = new Track();
    ApplyInput(track, input);
    db.Tracks.Add(track);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tracks/{track.Id}", track);
}).Produces<Track>(201).ProducesValidationProblem();

tracks.MapPut("/{id:int}", async Task<IResult> (int id, TrackInputModel input, AppDbContext db) =>
{
    var track = await db.Tracks.FindAsync(id);
    if (track is null) return Results.NotFound();
    var errors = Validate(input);
    if (errors.Count != 0) return Results.ValidationProblem(errors);
    ApplyInput(track, input);
    await db.SaveChangesAsync();
    return Results.Ok(track);
}).Produces<Track>().Produces(404).ProducesValidationProblem();

tracks.MapDelete("/{id:int}", async Task<IResult> (int id, AppDbContext db) =>
{
    var track = await db.Tracks.FindAsync(id);
    if (track is null) return Results.NotFound();
    db.Tracks.Remove(track);
    await db.SaveChangesAsync();
    return Results.NoContent();
}).Produces(204).Produces(404);

// Четыре самостоятельных LINQ-запроса, выполняемых в PostgreSQL.
tracks.MapGet("/long", async (AppDbContext db, int min = 200) =>
    Results.Ok(await db.Tracks.AsNoTracking().Where(x => x.DurationSeconds > min)
        .OrderBy(x => x.Id).ToListAsync()));
tracks.MapGet("/sorted", async (AppDbContext db) =>
    Results.Ok(await db.Tracks.AsNoTracking().OrderBy(x => x.DurationSeconds)
        .ThenBy(x => x.Id).ToListAsync()));
tracks.MapGet("/available", async (AppDbContext db) =>
    Results.Ok(await db.Tracks.AsNoTracking().Where(x => x.IsAvailable)
        .OrderBy(x => x.Title).ToListAsync()));
tracks.MapGet("/statistics", async (AppDbContext db) =>
    Results.Ok(await db.Tracks.AsNoTracking().GroupBy(x => x.Genre)
        .Select(g => new { Genre = g.Key, Count = g.Count(), TotalSeconds = g.Sum(x => x.DurationSeconds) })
        .OrderBy(x => x.Genre).ToListAsync()));

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");

static IQueryable<Track> Search(AppDbContext db, string? search)
{
    var query = db.Tracks.AsNoTracking();
    if (string.IsNullOrWhiteSpace(search)) return query;
    var term = search.Trim().ToLowerInvariant();
    return query.Where(x => x.Title.ToLower().Contains(term)
        || x.ArtistName.ToLower().Contains(term) || x.AlbumTitle.ToLower().Contains(term)
        || x.Genre.ToLower().Contains(term) || x.TrackType.ToLower().Contains(term));
}

static void ApplyInput(Track track, TrackInputModel input)
{
    track.Title = input.Title.Trim();
    track.ArtistName = input.ArtistName.Trim();
    track.AlbumTitle = input.AlbumTitle.Trim();
    track.Genre = input.Genre.Trim();
    track.DurationSeconds = input.DurationSeconds;
    track.ReleaseYear = input.ReleaseYear;
    track.TrackType = input.TrackType.Trim();
    track.CoverImage = input.CoverImage.Trim();
    track.IsAvailable = input.IsAvailable;
    track.Description = input.Description?.Trim() ?? "";
}

static Dictionary<string, string[]> Validate(TrackInputModel input)
{
    var results = new List<ValidationResult>();
    Validator.TryValidateObject(input, new ValidationContext(input), results, true);
    if (input.CoverImage?.Length > 200)
        results.Add(new ValidationResult("Путь слишком длинный.", new[] { nameof(input.CoverImage) }));
    return results.SelectMany(r => r.MemberNames.DefaultIfEmpty("")
        .Select(m => new { Member = m, Error = r.ErrorMessage ?? "Ошибка" }))
        .GroupBy(x => x.Member).ToDictionary(g => g.Key, g => g.Select(x => x.Error).ToArray());
}
