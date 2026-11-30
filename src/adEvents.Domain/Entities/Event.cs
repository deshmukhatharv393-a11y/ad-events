using adEvents.Domain.Enums;

namespace adEvents.Domain.Entities;

public class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Venue { get; set; } = "";
    public DateTime StartsAtUtc { get; set; }
    public int Capacity { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public EventStatus Status { get; private set; } = EventStatus.Draft;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string OrganiserId { get; set; } = "";

    public List<Booking> Bookings { get; set; } = new();

    public int ConfirmedCount => Bookings.Count(b => b.Status == BookingStatus.Confirmed);
    
    public int SeatsLeft => Capacity - ConfirmedCount;

        public void Publish()
    {
        if (Status != EventStatus.Draft)
            throw new DomainException("Only a draft event can be published.");
        if (StartsAtUtc <= DateTime.UtcNow)
            throw new DomainException("Cannot publish an event that starts in the past.");
        Status = EventStatus.Published;
    }

    public void Cancel()
    {
        if (Status is EventStatus.Cancelled or EventStatus.Completed)
            throw new DomainException($"A {Status.ToString().ToLower()} event cannot be cancelled.");
        Status = EventStatus.Cancelled;
    }
}