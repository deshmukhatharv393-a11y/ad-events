using adEvents.Application.Interfaces;
using adEvents.Domain.Entities;
using adEvents.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace adEvents.Infrastructure.Persistence;

public class EventRepository(AppDbContext db) : IEventRepository
{
    public Task<Event?> GetByIdAsync(int id) =>
        db.Events
            .Include(e => e.Category)
            .Include(e => e.Bookings)
            .FirstOrDefaultAsync(e => e.Id == id);

    public Task<List<Event>> ListAsync(bool publishedOnly)
    {
        var query = db.Events.Include(e => e.Category).Include(e => e.Bookings).AsQueryable();
        if (publishedOnly)
            query = query.Where(e => e.Status == EventStatus.Published);
        return query.OrderBy(e => e.StartsAtUtc).ToListAsync();
    }

    public Task<List<Category>> ListCategoriesAsync() =>
        db.Categories.OrderBy(c => c.Name).ToListAsync();

    public Task<bool> CategoryExistsAsync(int categoryId) =>
        db.Categories.AnyAsync(c => c.Id == categoryId);

    public void Add(Event ev) => db.Events.Add(ev);
}
