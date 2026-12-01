namespace adEvents.Application.DTOs;

public record CreateEventRequest(
    string Title,
    string Description,
    string Venue,
    DateTime StartsAtUtc,
    int Capacity,
    int CategoryId);

public record UpdateEventRequest(
    string Title,
    string Description,
    string Venue,
    DateTime StartsAtUtc,
    int Capacity,
    int CategoryId);

public record EventResponse(
    int Id,
    string Title,
    string Description,
    string Venue,
    DateTime StartsAtUtc,
    int Capacity,
    int SeatsLeft,
    string Status,
    int CategoryId,
    string CategoryName,
    string OrganiserId);
