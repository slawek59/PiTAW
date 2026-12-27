namespace PiTAW.Core.Domain;

public class Series : MediaItem
{
    public Series(string title, Genre genre, int episodeCount, int episodeMinutes)
        : base(title, genre)
    {
        ValidateEpisodes(episodeCount, episodeMinutes);
        EpisodeCount = episodeCount;
        EpisodeMinutes = episodeMinutes;
    }

    public int EpisodeCount { get; private set; }
    public int EpisodeMinutes { get; private set; }

    public override int GetWatchTimeMinutes()
    {
        return EpisodeCount * EpisodeMinutes;
    }

    // Validate everything first, so a failed update changes nothing
    public void Update(string title, Genre genre, int episodeCount, int episodeMinutes)
    {
        ValidateEpisodes(episodeCount, episodeMinutes);
        UpdateDetails(title, genre);
        EpisodeCount = episodeCount;
        EpisodeMinutes = episodeMinutes;
    }

    private static void ValidateEpisodes(int episodeCount, int episodeMinutes)
    {
        if (episodeCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(episodeCount), "Episode count must be positive.");
        }

        if (episodeMinutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(episodeMinutes), "Episode length must be positive.");
        }
    }
}
