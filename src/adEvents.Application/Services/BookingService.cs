using adEvents.Application.DTOs;
using adEvents.Application.Exceptions;
using adEvents.Application.Interfaces;
using adEvents.Domain;
using adEvents.Domain.Entities;
using adEvents.Domain.Enums;

namespace adEvents.Application.Services;

public class BookingService(
    IEventRepository events,
    IBookingRepository bookings,
    INotificationService notifications,
    IUnitOfWork uow) : IBookingService
{
    public Task<BookingResponse> BookAsync(int eventId, string userId) =>
        uow.ExecuteInTransactionAsync(async () =>
        {
            var ev = await events.GetByIdAsync(eventId)
                     ?? throw new NotFoundException("Event not found.");

            if (ev.Status != EventStatus.Published)
                throw new DomainException("This event is not open for registration.");
            if (ev.StartsAtUtc <= DateTime.UtcNow)
                throw new DomainException("This event has already started.");
            if (await bookings.HasActiveBookingAsync(eventId, userId))
                throw new DomainException("You are already registered for this event.");

            var confirmed = await bookings.CountConfirmedAsync(eventId);
            var status = confirmed < ev.Capacity ? BookingStatus.Confirmed : BookingStatus.Waitlisted;

            var booking = new Booking { EventId = eventId, UserId = userId, Status = status };
            bookings.Add(booking);
            await uow.SaveChangesAsync();

            await notifications.NotifyAsync(userId,
                status == BookingStatus.Confirmed
                    ? $"Booking confirmed for '{ev.Title}'."
                    : $"'{ev.Title}' is full. You are on the waitlist.");

            return new BookingResponse(booking.Id, ev.Id, ev.Title, ev.Venue, ev.StartsAtUtc,
                booking.Status.ToString(), booking.CreatedAtUtc, booking.CancelledAtUtc);
        });

    public async Task<BookingResponse> CancelAsync(int bookingId, string userId)
    {
        var booking = await bookings.GetByIdAsync(bookingId);
        if (booking is null || booking.UserId != userId)
            throw new NotFoundException("Booking not found.");

        if (booking.Event!.StartsAtUtc <= DateTime.UtcNow)
            throw new DomainException("You cannot cancel a booking after the event has started.");

        booking.Cancel();                    // throws DomainException if already cancelled
        await uow.SaveChangesAsync();

        await notifications.NotifyAsync(userId, $"Booking cancelled for '{booking.Event.Title}'.");
        return ToResponse(booking);
    }

    public async Task<List<BookingResponse>> MineAsync(string userId)
    {
        var list = await bookings.ListForUserAsync(userId);
        return list.Select(ToResponse).ToList();
    }

    public async Task<List<EventBookingResponse>> ForEventAsync(int eventId, string userId, bool isSuperAdmin)
    {
        var ev = await events.GetByIdAsync(eventId)
                 ?? throw new NotFoundException("Event not found.");
        if (!isSuperAdmin && ev.OrganiserId != userId)
            throw new ForbiddenException("You can only view bookings for your own events.");

        return await bookings.ListForEventAsync(eventId);
    }

    private static BookingResponse ToResponse(Booking b) => new(
        b.Id, b.EventId, b.Event!.Title, b.Event.Venue, b.Event.StartsAtUtc,
        b.Status.ToString(), b.CreatedAtUtc, b.CancelledAtUtc);
}
