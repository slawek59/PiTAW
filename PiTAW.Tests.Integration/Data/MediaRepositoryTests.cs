using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PiTAW.Core.Domain;
using PiTAW.Data;

namespace PiTAW.Tests.Integration.Data;

// Uses a real SQLite database kept in memory, a new one for every test
public class MediaRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;

    public MediaRepositoryTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        using var context = CreateContext();
        context.Database.Migrate();
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    [Fact]
    public async Task AddAsync_WatchedMovie_SavesAllFields()
    {
        var date = new DateTime(2026, 12, 20);
        var movie = new Movie("Inception", Genre.SciFi, 148);
        movie.MarkAsWatched(date);
        movie.Rate(9, "Great ending");

        await AddAsync(movie);

        var saved = Assert.IsType<Movie>(await GetByIdAsync(movie.Id));
        Assert.Equal("Inception", saved.Title);
        Assert.Equal(Genre.SciFi, saved.Genre);
        Assert.Equal(148, saved.DurationMinutes);
        Assert.True(saved.IsWatched);
        Assert.Equal(date, saved.WatchedOn);
        Assert.Equal(9, saved.Rating);
        Assert.Equal("Great ending", saved.Review);
    }

    [Fact]
    public async Task GetAllAsync_MovieAndSeries_ReturnsCorrectTypesSortedByTitle()
    {
        await AddAsync(new Movie("Inception", Genre.SciFi, 148));
        await AddAsync(new Series("Dark", Genre.SciFi, 26, 55));

        using var context = CreateContext();
        var items = await new MediaRepository(context).GetAllAsync();

        Assert.Equal(2, items.Count);
        var series = Assert.IsType<Series>(items[0]);
        Assert.Equal(26, series.EpisodeCount);
        Assert.Equal(55, series.EpisodeMinutes);
        Assert.IsType<Movie>(items[1]);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        Assert.Null(await GetByIdAsync(999));
    }

    [Fact]
    public async Task UpdateAsync_ChangedMovie_SavesChanges()
    {
        var movie = new Movie("Inception", Genre.SciFi, 148);
        await AddAsync(movie);

        using (var context = CreateContext())
        {
            movie.Update("Heat", Genre.Thriller, 170);
            await new MediaRepository(context).UpdateAsync(movie);
        }

        var saved = Assert.IsType<Movie>(await GetByIdAsync(movie.Id));
        Assert.Equal("Heat", saved.Title);
        Assert.Equal(Genre.Thriller, saved.Genre);
        Assert.Equal(170, saved.DurationMinutes);
    }

    [Fact]
    public async Task DeleteAsync_OneOfTwoMovies_RemovesOnlyThatOne()
    {
        var first = new Movie("Inception", Genre.SciFi, 148);
        var second = new Movie("Heat", Genre.Thriller, 170);
        await AddAsync(first);
        await AddAsync(second);

        using (var context = CreateContext())
        {
            await new MediaRepository(context).DeleteAsync(first);
        }

        Assert.Null(await GetByIdAsync(first.Id));
        Assert.NotNull(await GetByIdAsync(second.Id));
    }

    // A new context for every step, so data is really read from the database
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        return new AppDbContext(options);
    }

    private async Task AddAsync(MediaItem item)
    {
        using var context = CreateContext();
        await new MediaRepository(context).AddAsync(item);
    }

    private async Task<MediaItem?> GetByIdAsync(int id)
    {
        using var context = CreateContext();
        return await new MediaRepository(context).GetByIdAsync(id);
    }
}
