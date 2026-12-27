using Microsoft.EntityFrameworkCore;
using PiTAW.Core.Domain;
using PiTAW.Core.Repositories;

namespace PiTAW.Data;

public class MediaRepository : IMediaRepository
{
    private readonly AppDbContext _context;

    public MediaRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<MediaItem>> GetAllAsync()
    {
        return _context.MediaItems.OrderBy(item => item.Title).ToListAsync();
    }

    public Task<MediaItem?> GetByIdAsync(int id)
    {
        return _context.MediaItems.FirstOrDefaultAsync(item => item.Id == id);
    }

    public async Task AddAsync(MediaItem item)
    {
        _context.MediaItems.Add(item);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(MediaItem item)
    {
        _context.MediaItems.Update(item);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(MediaItem item)
    {
        _context.MediaItems.Remove(item);
        await _context.SaveChangesAsync();
    }
}
