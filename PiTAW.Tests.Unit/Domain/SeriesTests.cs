using PiTAW.Core.Domain;

namespace PiTAW.Tests.Unit.Domain;

public class SeriesTests
{
    [Fact]
    public void Constructor_ValidData_SetsProperties()
    {
        var series = new Series("Dark", Genre.SciFi, 26, 55);

        Assert.Equal("Dark", series.Title);
        Assert.Equal(26, series.EpisodeCount);
        Assert.Equal(55, series.EpisodeMinutes);
        Assert.Equal(WatchStatus.ToWatch, series.Status);
    }

    [Theory]
    [InlineData(0, 55)]
    [InlineData(26, 0)]
    public void Constructor_NotPositiveNumbers_ThrowsArgumentOutOfRange(int episodeCount, int episodeMinutes)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Series("Dark", Genre.SciFi, episodeCount, episodeMinutes));
    }

    [Fact]
    public void GetWatchTimeMinutes_Series_IsEpisodesTimesLength()
    {
        var series = new Series("Dark", Genre.SciFi, 26, 55);

        Assert.Equal(1430, series.GetWatchTimeMinutes());
    }

    [Fact]
    public void GetWatchTimeMinutes_Movie_IsDuration()
    {
        var movie = new Movie("Inception", Genre.SciFi, 148);

        Assert.Equal(148, movie.GetWatchTimeMinutes());
    }

    // The caller works with MediaItem and does not care which type it is
    [Fact]
    public void GetWatchTimeMinutes_MixedList_SumsEachTypeCorrectly()
    {
        var items = new List<MediaItem>
        {
            new Movie("Inception", Genre.SciFi, 148),
            new Series("Dark", Genre.SciFi, 26, 55)
        };

        var total = items.Sum(item => item.GetWatchTimeMinutes());

        Assert.Equal(1578, total);
    }

    [Fact]
    public void Update_ValidData_ChangesDetails()
    {
        var series = new Series("Dark", Genre.SciFi, 26, 55);

        series.Update("Chernobyl", Genre.Drama, 5, 65);

        Assert.Equal("Chernobyl", series.Title);
        Assert.Equal(Genre.Drama, series.Genre);
        Assert.Equal(5, series.EpisodeCount);
        Assert.Equal(65, series.EpisodeMinutes);
    }

    // A failed update must not leave the series half changed
    [Theory]
    [InlineData("", 5, 65)]
    [InlineData("Chernobyl", 0, 65)]
    [InlineData("Chernobyl", 5, 0)]
    public void Update_InvalidData_ThrowsAndChangesNothing(string title, int episodeCount, int episodeMinutes)
    {
        var series = new Series("Dark", Genre.SciFi, 26, 55);

        Assert.ThrowsAny<ArgumentException>(() => series.Update(title, Genre.Drama, episodeCount, episodeMinutes));

        Assert.Equal("Dark", series.Title);
        Assert.Equal(Genre.SciFi, series.Genre);
        Assert.Equal(26, series.EpisodeCount);
        Assert.Equal(55, series.EpisodeMinutes);
    }
}
