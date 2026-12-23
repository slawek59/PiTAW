namespace PiTAW.Core.Domain;

public class Movie : MediaItem
{
    public Movie(string title, Genre genre, int durationMinutes)
        : base(title, genre)
    {
    }

    public int DurationMinutes { get; private set; }
}
