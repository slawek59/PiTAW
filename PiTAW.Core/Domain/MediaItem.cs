namespace PiTAW.Core.Domain;

// Base class for everything the user can track: a movie or a series
public abstract class MediaItem
{
    public const int MinRating = 1;
    public const int MaxRating = 10;

    protected MediaItem(string title, Genre genre)
    {
        Title = CleanTitle(title);
        Genre = genre;
        Status = WatchStatus.ToWatch;
    }

    public int Id { get; private set; }
    public string Title { get; private set; }
    public Genre Genre { get; private set; }
    public WatchStatus Status { get; private set; }
    public DateTime? WatchedOn { get; private set; }
    public int? Rating { get; private set; }
    public string? Review { get; private set; }

    public bool IsWatched => Status == WatchStatus.Watched;

    // Each type knows how to compute its own watch time (polymorphism)
    public abstract int GetWatchTimeMinutes();

    public void MarkAsWatched(DateTime watchedOn)
    {
        Status = WatchStatus.Watched;
        WatchedOn = watchedOn;
    }

    public void MarkAsToWatch()
    {
        Status = WatchStatus.ToWatch;
        WatchedOn = null;
        Rating = null;
        Review = null;
    }

    public void Rate(int rating, string? review = null)
    {
        if (!IsWatched)
        {
            throw new InvalidOperationException("Only watched items can be rated.");
        }

        if (rating < MinRating || rating > MaxRating)
        {
            throw new ArgumentOutOfRangeException(nameof(rating), $"Rating must be between {MinRating} and {MaxRating}.");
        }

        Rating = rating;
        Review = string.IsNullOrWhiteSpace(review) ? null : review.Trim();
    }

    protected void UpdateDetails(string title, Genre genre)
    {
        Title = CleanTitle(title);
        Genre = genre;
    }

    private static string CleanTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        return title.Trim();
    }
}
