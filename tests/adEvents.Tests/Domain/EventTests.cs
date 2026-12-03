using adEvents.Domain;
using adEvents.Domain.Entities;
using adEvents.Domain.Enums;
using Xunit;

namespace adEvents.Tests.Domain;

public class EventTests
{
    private static Event NewEvent(int daysFromNow = 7, int capacity = 2) => new()
    {
        Title = "Test event",
        Venue = "Somewhere",
        Capacity = capacity,
        StartsAtUtc = DateTime.UtcNow.AddDays(daysFromNow)
    };

    [Fact]
    public void New_event_starts_as_draft()
    {
        Assert.Equal(EventStatus.Draft, NewEvent().Status);
    }

    [Fact]
    public void Publish_moves_a_draft_to_published()
    {
        var ev = NewEvent();
        ev.Publish();
        Assert.Equal(EventStatus.Published, ev.Status);
    }

    [Fact]
    public void Publish_fails_for_an_event_in_the_past()
    {
        var ev = NewEvent(daysFromNow: -1);
        Assert.Throws<DomainException>(() => ev.Publish());
    }

    [Fact]
    public void Publish_fails_when_already_published()
    {
        var ev = NewEvent();
        ev.Publish();
        Assert.Throws<DomainException>(() => ev.Publish());
    }

    [Fact]
    public void Cancel_works_on_a_published_event()
    {
        var ev = NewEvent();
        ev.Publish();
        ev.Cancel();
        Assert.Equal(EventStatus.Cancelled, ev.Status);
    }

    [Fact]
    public void Cancel_fails_when_already_cancelled()
    {
        var ev = NewEvent();
        ev.Cancel();
        Assert.Throws<DomainException>(() => ev.Cancel());
    }

    [Fact]
    public void Seats_left_counts_only_confirmed_bookings()
    {
        var ev = NewEvent(capacity: 3);
        ev.Bookings.Add(new Booking { Status = BookingStatus.Confirmed });
        ev.Bookings.Add(new Booking { Status = BookingStatus.Waitlisted });
        ev.Bookings.Add(new Booking { Status = BookingStatus.Cancelled });

        Assert.Equal(1, ev.ConfirmedCount);
        Assert.Equal(2, ev.SeatsLeft);
    }
}
