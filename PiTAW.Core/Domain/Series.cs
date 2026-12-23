namespace PiTAW.Core.Domain;

public class Series : MediaItem
{
    public Series(string title, Genre genre, int episodeCount, int episodeMinutes)
        : base(title, genre)
    {
        throw new NotImplementedException();
    }

    public int EpisodeCount { get; private set; }
    public int EpisodeMinutes { get; private set; }

    public override int GetWatchTimeMinutes()
    {
        throw new NotImplementedException();
    }
}
