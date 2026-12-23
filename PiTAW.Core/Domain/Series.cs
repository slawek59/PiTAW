namespace PiTAW.Core.Domain;

public class Series : MediaItem
{
    public Series(string title, Genre genre, int episodeCount, int episodeMinutes)
        : base(title, genre)
    {
        if (episodeCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(episodeCount), "Episode count must be positive.");
        }

        if (episodeMinutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(episodeMinutes), "Episode length must be positive.");
        }

        EpisodeCount = episodeCount;
        EpisodeMinutes = episodeMinutes;
    }

    public int EpisodeCount { get; private set; }
    public int EpisodeMinutes { get; private set; }

    public override int GetWatchTimeMinutes()
    {
        return EpisodeCount * EpisodeMinutes;
    }
}
