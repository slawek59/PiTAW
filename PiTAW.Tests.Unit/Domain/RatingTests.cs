using PiTAW.Core.Domain;

namespace PiTAW.Tests.Unit.Domain;

public class RatingTests
{
    private static Movie WatchedMovie()
    {
        var movie = new Movie("Inception", Genre.SciFi, 148);
        movie.MarkAsWatched(new DateTime(2026, 12, 20));
        return movie;
    }

    [Fact]
    public void Rate_UnwatchedItem_ThrowsInvalidOperation()
    {
        var movie = new Movie("Inception", Genre.SciFi, 148);

        Assert.Throws<InvalidOperationException>(() => movie.Rate(8));
        Assert.Null(movie.Rating);
    }

    // Boundaries: 1 and 10 are the last valid values
    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    public void Rate_BoundaryValue_IsAccepted(int rating)
    {
        var movie = WatchedMovie();

        movie.Rate(rating);

        Assert.Equal(rating, movie.Rating);
    }

    // Just outside the boundaries: 0 and 11 must be rejected
    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Rate_OutOfRange_ThrowsArgumentOutOfRange(int rating)
    {
        var movie = WatchedMovie();

        Assert.Throws<ArgumentOutOfRangeException>(() => movie.Rate(rating));
        Assert.Null(movie.Rating);
    }

    [Fact]
    public void Rate_WithReview_SavesTrimmedReview()
    {
        var movie = WatchedMovie();

        movie.Rate(9, "  Great ending  ");

        Assert.Equal("Great ending", movie.Review);
    }

    [Fact]
    public void Rate_BlankReview_SavesNull()
    {
        var movie = WatchedMovie();

        movie.Rate(9, "   ");

        Assert.Null(movie.Review);
    }
}
