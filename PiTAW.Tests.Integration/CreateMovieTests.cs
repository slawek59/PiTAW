using System.Net;
using System.Text.RegularExpressions;

namespace PiTAW.Tests.Integration;

// Sends the real form and checks the result on the list
public class CreateMovieTests : IDisposable
{
    private const string FormUrl = "/Movies/Create";

    private readonly TestAppFactory _factory = new();
    private readonly HttpClient _client;

    public CreateMovieTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task Post_ValidForm_ShowsMovieOnList()
    {
        // The client follows the redirect, so the response is the list page
        var response = await SendFormAsync("Heat", "Thriller", "170");

        var html = await response.Content.ReadAsStringAsync();
        Assert.Equal("/", response.RequestMessage?.RequestUri?.AbsolutePath);
        Assert.Contains("<td>Heat</td>", html);
        Assert.Contains("<td>Thriller</td>", html);
        Assert.Contains("<td>170 min</td>", html);
        Assert.Contains("<td>To watch</td>", html);
    }

    [Theory]
    [InlineData("", "Thriller", "170", "Title is required.")]
    [InlineData("   ", "Thriller", "170", "Title is required.")]
    [InlineData("Heat", "Thriller", "", "Duration is required.")]
    [InlineData("Heat", "Thriller", "0", "Duration must be at least 1 minute.")]
    [InlineData("Heat", "999", "170", "is invalid")]
    public async Task Post_InvalidForm_ShowsErrorAndSavesNothing(string title, string genre, string duration, string error)
    {
        var response = await SendFormAsync(title, genre, duration);

        Assert.Contains(error, await response.Content.ReadAsStringAsync());
        Assert.Contains("Your list is empty", await _client.GetStringAsync("/"));
    }

    // Protects from forms sent by other websites (CSRF)
    [Fact]
    public async Task Post_WithoutToken_ReturnsBadRequest()
    {
        var response = await _client.PostAsync(FormUrl, CreateForm("Heat", "Thriller", "170"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<HttpResponseMessage> SendFormAsync(string title, string genre, string duration)
    {
        var html = await _client.GetStringAsync(FormUrl);
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\".*?value=\"(.+?)\"").Groups[1].Value;

        return await _client.PostAsync(FormUrl, CreateForm(title, genre, duration, token));
    }

    private static FormUrlEncodedContent CreateForm(string title, string genre, string duration, string token = "")
    {
        return new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Title"] = title,
            ["Genre"] = genre,
            ["DurationMinutes"] = duration,
            ["__RequestVerificationToken"] = token
        });
    }
}
