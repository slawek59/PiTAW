using PiTAW.Core.Domain;

namespace PiTAW.Core.Repositories;

// Hides the database from the rest of the app, so unit tests can use a fake
public interface IMediaRepository
{
    Task<List<MediaItem>> GetAllAsync();
    Task<MediaItem?> GetByIdAsync(int id);
    Task AddAsync(MediaItem item);
    Task UpdateAsync(MediaItem item);
    Task DeleteAsync(MediaItem item);
}
