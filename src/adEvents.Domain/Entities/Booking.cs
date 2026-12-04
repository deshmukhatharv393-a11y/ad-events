using adEvents.Domain.Enums;

namespace adEvents.Domain.Entities;

public class Booking
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public Event? Event { get; set; }

    public string UserId { get; set; } = "";
    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CancelledAtUtc { get; set; }

    public void Cancel()
    {
        if (Status == BookingStatus.Cancelled)
            throw new DomainException("Booking is already cancelled.");
        Status = BookingStatus.Cancelled;
        CancelledAtUtc = DateTime.UtcNow;
    }
}