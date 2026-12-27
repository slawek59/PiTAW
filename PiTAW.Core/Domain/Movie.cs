namespace PiTAW.Core.Domain;

public class Movie : MediaItem
{
    public Movie(string title, Genre genre, int durationMinutes)
        : base(title, genre)
    {
        ValidateDuration(durationMinutes);
        DurationMinutes = durationMinutes;
    }

    public int DurationMinutes { get; private set; }

    public override int GetWatchTimeMinutes()
    {
        return DurationMinutes;
    }

    // Validate everything first, so a failed update changes nothing
    public void Update(string title, Genre genre, int durationMinutes)
    {
        ValidateDuration(durationMinutes);
        UpdateDetails(title, genre);
        DurationMinutes = durationMinutes;
    }

    private static void ValidateDuration(int durationMinutes)
    {
        if (durationMinutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationMinutes), "Duration must be positive.");
        }
    }
}
