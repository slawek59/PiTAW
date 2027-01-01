using System.Net;
using PiTAW.Core.Domain;

namespace PiTAW.Tests.Integration;

public class EditMovieTests : IDisposable
{
    private readonly TestAppFactory _factory = new();
    private readonly HttpClient _client;

    public EditMovieTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task Get_ExistingMovie_ShowsFormWithItsData()
    {
        var movie = await SaveRatedMovieAsync();

        var html = await _client.GetStringAsync($"/Movies/Edit/{movie.Id}");

        Assert.Contains("value=\"Inception\"", html);
        Assert.Contains("value=\"148\"", html);
        Assert.Matches("<option selected=\"selected\"[^>]*>SciFi</option>", html);
    }

    [Fact]
    public async Task Post_ValidForm_ShowsChangesOnListAndKeepsRating()
    {
        var movie = await SaveRatedMovieAsync();

        var response = await _client.SendFormAsync($"/Movies/Edit/{movie.Id}", CreateFields("Heat", "Thriller", "170"));

        var html = await response.Content.ReadAsStringAsync();
        Assert.Equal("/", response.RequestMessage?.RequestUri?.AbsolutePath);
        Assert.Contains("<td>Heat</td>", html);
        Assert.Contains("<td>Thriller</td>", html);
        Assert.Contains("<td>170 min</td>", html);
        Assert.Contains("<td>9/10</td>", html);
        Assert.DoesNotContain("Inception", html);
    }

    [Fact]
    public async Task Post_EmptyTitle_ShowsErrorAndChangesNothing()
    {
        var movie = await SaveRatedMovieAsync();

        var response = await _client.SendFormAsync($"/Movies/Edit/{movie.Id}", CreateFields("", "Thriller", "170"));

        Assert.Contains("Title is required.", await response.Content.ReadAsStringAsync());
        Assert.Contains("<td>Inception</td>", await _client.GetStringAsync("/"));
    }

    [Fact]
    public async Task Get_UnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/Movies/Edit/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Series have different fields, so the movie form is not for them
    [Fact]
    public async Task Get_List_HasEditLinkOnlyForMovie()
    {
        var movie = await SaveRatedMovieAsync();
        var series = new Series("Dark", Genre.SciFi, 26, 55);
        await _factory.SaveAsync(series);

        var html = await _client.GetStringAsync("/");

        Assert.Contains($"href=\"/Movies/Edit/{movie.Id}\"", html);
        Assert.DoesNotContain($"href=\"/Movies/Edit/{series.Id}\"", html);
    }

    private async Task<Movie> SaveRatedMovieAsync()
    {
        var movie = new Movie("Inception", Genre.SciFi, 148);
        movie.MarkAsWatched(new DateTime(2026, 12, 20));
        movie.Rate(9);
        await _factory.SaveAsync(movie);
        return movie;
    }

    private static Dictionary<string, string> CreateFields(string title, string genre, string duration)
    {
        return new Dictionary<string, string>
        {
            ["Title"] = title,
            ["Genre"] = genre,
            ["DurationMinutes"] = duration
        };
    }
}
