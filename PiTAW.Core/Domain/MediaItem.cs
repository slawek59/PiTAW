namespace PiTAW.Core.Domain;

// Base class for everything the user can track: a movie or a series
public abstract class MediaItem
{
    protected MediaItem(string title, Genre genre)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        Title = title.Trim();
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

    public void MarkAsWatched(DateTime watchedOn)
    {
        Status = WatchStatus.Watched;
        WatchedOn = watchedOn;
    }

    public void Rate(int rating, string? review = null)
    {
        throw new NotImplementedException();
    }
}
