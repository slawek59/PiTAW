using PiTAW.Core.Domain;
using PiTAW.Core.Repositories;

namespace PiTAW.Tests.Unit.Fakes;

// Keeps items in a list instead of a database
public class FakeMediaRepository : IMediaRepository
{
    public List<MediaItem> Items { get; } = new();

    public Task<List<MediaItem>> GetAllAsync()
    {
        return Task.FromResult(Items.OrderBy(item => item.Title).ToList());
    }

    public Task<MediaItem?> GetByIdAsync(int id)
    {
        return Task.FromResult(Items.FirstOrDefault(item => item.Id == id));
    }

    public Task AddAsync(MediaItem item)
    {
        // The real database sets the id, here we have to do it ourselves
        typeof(MediaItem).GetProperty(nameof(MediaItem.Id))!.SetValue(item, Items.Count + 1);
        Items.Add(item);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(MediaItem item)
    {
        // Nothing to do, the list already holds the changed object
        return Task.CompletedTask;
    }

    public Task DeleteAsync(MediaItem item)
    {
        Items.Remove(item);
        return Task.CompletedTask;
    }
}
