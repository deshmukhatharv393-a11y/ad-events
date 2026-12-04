using adEvents.Domain.Entities;

namespace adEvents.Application.DTOs;

public static class EventMapping
{
    public static EventResponse ToResponse(this Event e) => new(
        e.Id,
        e.Title,
        e.Description,
        e.Venue,
        e.StartsAtUtc,
        e.Capacity,
        e.SeatsLeft,
        e.Status.ToString(),
        e.CategoryId,
        e.Category?.Name ?? "",
        e.OrganiserId);
}