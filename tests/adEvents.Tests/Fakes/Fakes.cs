using adEvents.Application.DTOs;
using adEvents.Application.Interfaces;
using adEvents.Domain.Entities;
using adEvents.Domain.Enums;

namespace adEvents.Tests.Fakes;

public class FakeEventRepository : IEventRepository
{
    public Dictionary<int, Event> Items { get; } = new();

    public Task<Event?> GetByIdAsync(int id) =>
        Task.FromResult(Items.GetValueOrDefault(id));

    public Task<List<Event>> ListAsync(bool publishedOnly) =>
        Task.FromResult(Items.Values
            .Where(e => !publishedOnly || e.Status == EventStatus.Published).ToList());

    public Task<List<Category>> ListCategoriesAsync() => Task.FromResult(new List<Category>());
    public Task<bool> CategoryExistsAsync(int categoryId) => Task.FromResult(true);

    public void Add(Event ev)
    {
        if (ev.Id == 0) ev.Id = Items.Count + 1;
        Items[ev.Id] = ev;
    }
}

public class FakeBookingRepository(FakeEventRepository events) : IBookingRepository
{
    public List<Booking> Items { get; } = new();

    private Booking Attach(Booking b)
    {
        b.Event = events.Items.GetValueOrDefault(b.EventId);
        return b;
    }

    public Task<Booking?> GetByIdAsync(int id)
    {
        var b = Items.FirstOrDefault(x => x.Id == id);
        return Task.FromResult<Booking?>(b is null ? null : Attach(b));
    }

    public Task<List<Booking>> ListForUserAsync(string userId) =>
        Task.FromResult(Items.Where(b => b.UserId == userId).Select(Attach).ToList());

    public Task<List<EventBookingResponse>> ListForEventAsync(int eventId) =>
        Task.FromResult(Items.Where(b => b.EventId == eventId)
            .Select(b => new EventBookingResponse(
                b.Id, b.UserId, "Test User", "test@example.com", b.Status.ToString(), b.CreatedAtUtc))
            .ToList());

    public Task<bool> HasActiveBookingAsync(int eventId, string userId) =>
        Task.FromResult(Items.Any(b =>
            b.EventId == eventId && b.UserId == userId && b.Status != BookingStatus.Cancelled));

    public Task<int> CountConfirmedAsync(int eventId) =>
        Task.FromResult(Items.Count(b =>
            b.EventId == eventId && b.Status == BookingStatus.Confirmed));

    public void Add(Booking booking)
    {
        booking.Id = Items.Count + 1;
        Items.Add(booking);
    }
}

public class FakeNotificationService : INotificationService
{
    public List<string> Messages { get; } = new();

    public Task NotifyAsync(string userId, string message)
    {
        Messages.Add(message);
        return Task.CompletedTask;
    }
}

public class FakeUnitOfWork : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);
    public Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> action) => action();
}
