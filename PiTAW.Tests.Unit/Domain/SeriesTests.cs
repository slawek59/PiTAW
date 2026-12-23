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
}
