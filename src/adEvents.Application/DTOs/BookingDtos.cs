namespace adEvents.Application.DTOs;

public record BookingResponse(
    int Id,
    int EventId,
    string EventTitle,
    string Venue,
    DateTime StartsAtUtc,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? CancelledAtUtc);

public record EventBookingResponse(
    int Id,
    string UserId,
    string FullName,
    string Email,
    string Status,
    DateTime CreatedAtUtc);
