namespace PiTAW.Core.Domain;

public class Movie : MediaItem
{
    public Movie(string title, Genre genre, int durationMinutes)
        : base(title, genre)
    {
        if (durationMinutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Duration must be positive.");
        }

        DurationMinutes = durationMinutes;
    }

    public int DurationMinutes { get; private set; }

    public override int GetWatchTimeMinutes()
    {
        throw new NotImplementedException();
    }
}
