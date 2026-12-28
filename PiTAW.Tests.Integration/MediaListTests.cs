using Microsoft.Extensions.DependencyInjection;
using PiTAW.Core.Domain;
using PiTAW.Core.Repositories;

namespace PiTAW.Tests.Integration;

// The home page shows everything saved in the database
public class MediaListTests : IDisposable
{
    // A new app with an empty database for every test
    private readonly TestAppFactory _factory = new();

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task Get_EmptyDatabase_ShowsMessageInsteadOfTable()
    {
        var html = await GetHomePageAsync();

        Assert.Contains("Your list is empty", html);
        Assert.DoesNotContain("<table", html);
    }

    [Fact]
    public async Task Get_WatchedMovie_ShowsItsDetails()
    {
        var movie = new Movie("Inception", Genre.SciFi, 148);
        movie.MarkAsWatched(new DateTime(2026, 12, 20));
        movie.Rate(9);
        await SaveAsync(movie);

        var html = await GetHomePageAsync();

        Assert.Contains("<td>Inception</td>", html);
        Assert.Contains("<td>Movie</td>", html);
        Assert.Contains("<td>SciFi</td>", html);
        Assert.Contains("<td>148 min</td>", html);
        Assert.Contains("<td>Watched</td>", html);
        Assert.Contains("<td>9/10</td>", html);
    }

    [Fact]
    public async Task Get_UnwatchedSeries_ShowsTotalTimeAndNoRating()
    {
        await SaveAsync(new Series("Dark", Genre.SciFi, 26, 55));

        var html = await GetHomePageAsync();

        Assert.Contains("<td>Dark</td>", html);
        Assert.Contains("<td>Series</td>", html);
        Assert.Contains("<td>1430 min</td>", html);
        Assert.Contains("<td>To watch</td>", html);
        Assert.Contains("<td>-</td>", html);
    }

    private Task<string> GetHomePageAsync()
    {
        return _factory.CreateClient().GetStringAsync("/");
    }

    private async Task SaveAsync(MediaItem item)
    {
        using var scope = _factory.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IMediaRepository>();
        await repository.AddAsync(item);
    }
}
