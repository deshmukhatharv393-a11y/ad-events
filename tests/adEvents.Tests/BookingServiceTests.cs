using adEvents.Application.Exceptions;
using adEvents.Application.Services;
using adEvents.Domain;
using adEvents.Domain.Entities;
using adEvents.Tests.Fakes;
using Xunit;

namespace adEvents.Tests;

public class BookingServiceTests
{
    private readonly FakeEventRepository _events = new();
    private readonly FakeBookingRepository _bookings;
    private readonly FakeNotificationService _notes = new();
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        _bookings = new FakeBookingRepository(_events);
        _service = new BookingService(_events, _bookings, _notes, new FakeUnitOfWork());
    }

    private Event AddEvent(int capacity = 1, bool publish = true, string organiser = "org1")
    {
        var ev = new Event
        {
            Id = _events.Items.Count + 1,
            Title = "Test event",
            Venue = "Hall",
            Capacity = capacity,
            StartsAtUtc = DateTime.UtcNow.AddDays(7),
            OrganiserId = organiser
        };
        if (publish) ev.Publish();
        _events.Add(ev);
        return ev;
    }

    [Fact]
    public async Task Booking_with_a_free_seat_is_confirmed()
    {
        var ev = AddEvent(capacity: 2);
        var result = await _service.BookAsync(ev.Id, "user1");
        Assert.Equal("Confirmed", result.Status);
    }

    [Fact]
    public async Task Booking_a_full_event_is_waitlisted()
    {
        var ev = AddEvent(capacity: 1);
        await _service.BookAsync(ev.Id, "user1");
        var second = await _service.BookAsync(ev.Id, "user2");
        Assert.Equal("Waitlisted", second.Status);
    }

    [Fact]
    public async Task Booking_the_same_event_twice_is_rejected()
    {
        var ev = AddEvent(capacity: 5);
        await _service.BookAsync(ev.Id, "user1");
        await Assert.ThrowsAsync<DomainException>(() => _service.BookAsync(ev.Id, "user1"));
    }

    [Fact]
    public async Task Booking_an_unpublished_event_is_rejected()
    {
        var ev = AddEvent(publish: false);
        await Assert.ThrowsAsync<DomainException>(() => _service.BookAsync(ev.Id, "user1"));
    }

    [Fact]
    public async Task Booking_an_unknown_event_is_not_found()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.BookAsync(999, "user1"));
    }

    [Fact]
    public async Task Cancelling_your_own_booking_marks_it_cancelled()
    {
        var ev = AddEvent();
        var booking = await _service.BookAsync(ev.Id, "user1");
        var cancelled = await _service.CancelAsync(booking.Id, "user1");
        Assert.Equal("Cancelled", cancelled.Status);
    }

    [Fact]
    public async Task Cancelling_someone_elses_booking_is_not_found()
    {
        var ev = AddEvent();
        var booking = await _service.BookAsync(ev.Id, "user1");
        await Assert.ThrowsAsync<NotFoundException>(() => _service.CancelAsync(booking.Id, "user2"));
    }

    [Fact]
    public async Task Cancelling_frees_the_seat_for_the_next_person()
    {
        var ev = AddEvent(capacity: 1);
        var first = await _service.BookAsync(ev.Id, "user1");
        await _service.CancelAsync(first.Id, "user1");

        var next = await _service.BookAsync(ev.Id, "user3");
        Assert.Equal("Confirmed", next.Status);
    }

    [Fact]
    public async Task Booking_sends_a_notification()
    {
        var ev = AddEvent();
        await _service.BookAsync(ev.Id, "user1");
        Assert.Single(_notes.Messages);
        Assert.Contains("confirmed", _notes.Messages[0]);
    }

    [Fact]
    public async Task Another_organiser_cannot_view_the_bookings()
    {
        var ev = AddEvent(organiser: "org1");
        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _service.ForEventAsync(ev.Id, "org2", isSuperAdmin: false));
    }

    [Fact]
    public async Task The_super_admin_can_view_any_events_bookings()
    {
        var ev = AddEvent(organiser: "org1");
        await _service.BookAsync(ev.Id, "user1");
        var list = await _service.ForEventAsync(ev.Id, "admin", isSuperAdmin: true);
        Assert.Single(list);
    }
}
