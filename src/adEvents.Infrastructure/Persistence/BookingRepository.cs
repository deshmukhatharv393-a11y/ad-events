using adEvents.Application.DTOs;
using adEvents.Application.Interfaces;
using adEvents.Domain.Entities;
using adEvents.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace adEvents.Infrastructure.Persistence;

public class BookingRepository(AppDbContext db) : IBookingRepository
{
    public Task<Booking?> GetByIdAsync(int id) =>
        db.Bookings.Include(b => b.Event).FirstOrDefaultAsync(b => b.Id == id);

    public Task<List<Booking>> ListForUserAsync(string userId) =>
        db.Bookings
            .Include(b => b.Event)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAtUtc)
            .ToListAsync();

    public async Task<List<EventBookingResponse>> ListForEventAsync(int eventId)
    {
        var rows = await (
            from b in db.Bookings
            where b.EventId == eventId
            join u in db.Users on b.UserId equals u.Id
            orderby b.CreatedAtUtc
            select new { b.Id, UserId = u.Id, u.FullName, u.Email, b.Status, b.CreatedAtUtc }
        ).ToListAsync();

        return rows
            .Select(r => new EventBookingResponse(
                r.Id, r.UserId, r.FullName, r.Email ?? "", r.Status.ToString(), r.CreatedAtUtc))
            .ToList();
    }

    public Task<bool> HasActiveBookingAsync(int eventId, string userId) =>
        db.Bookings.AnyAsync(b =>
            b.EventId == eventId && b.UserId == userId && b.Status != BookingStatus.Cancelled);

    public Task<int> CountConfirmedAsync(int eventId) =>
        db.Bookings.CountAsync(b =>
            b.EventId == eventId && b.Status == BookingStatus.Confirmed);

    public void Add(Booking booking) => db.Bookings.Add(booking);
}
