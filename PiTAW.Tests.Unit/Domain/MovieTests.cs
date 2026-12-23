using PiTAW.Core.Domain;

namespace PiTAW.Tests.Unit.Domain;

public class MovieTests
{
    [Fact]
    public void Constructor_ValidData_SetsPropertiesAndStartsAsToWatch()
    {
        var movie = new Movie("  Inception  ", Genre.SciFi, 148);

        Assert.Equal("Inception", movie.Title);
        Assert.Equal(Genre.SciFi, movie.Genre);
        Assert.Equal(148, movie.DurationMinutes);
        Assert.Equal(WatchStatus.ToWatch, movie.Status);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyTitle_ThrowsArgumentException(string title)
    {
        Assert.Throws<ArgumentException>(() => new Movie(title, Genre.Drama, 120));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_DurationNotPositive_ThrowsArgumentOutOfRange(int duration)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Movie("Inception", Genre.SciFi, duration));
    }

    [Fact]
    public void IsWatched_NewMovie_IsFalse()
    {
        var movie = new Movie("Inception", Genre.SciFi, 148);

        Assert.False(movie.IsWatched);
        Assert.Null(movie.WatchedOn);
    }

    [Fact]
    public void MarkAsWatched_ChangesStatusAndSavesDate()
    {
        var movie = new Movie("Inception", Genre.SciFi, 148);
        var date = new DateTime(2026, 12, 20);

        movie.MarkAsWatched(date);

        Assert.True(movie.IsWatched);
        Assert.Equal(WatchStatus.Watched, movie.Status);
        Assert.Equal(date, movie.WatchedOn);
    }

    // A rating only makes sense for a watched item, so going back clears it
    [Fact]
    public void MarkAsToWatch_WatchedAndRated_ClearsDateRatingAndReview()
    {
        var movie = new Movie("Inception", Genre.SciFi, 148);
        movie.MarkAsWatched(new DateTime(2026, 12, 20));
        movie.Rate(9, "Great ending");

        movie.MarkAsToWatch();

        Assert.False(movie.IsWatched);
        Assert.Equal(WatchStatus.ToWatch, movie.Status);
        Assert.Null(movie.WatchedOn);
        Assert.Null(movie.Rating);
        Assert.Null(movie.Review);
    }
}
