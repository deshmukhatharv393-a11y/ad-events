using adEvents.Application.DTOs;
using adEvents.Application.Exceptions;
using adEvents.Application.Interfaces;
using adEvents.Domain;
using adEvents.Domain.Entities;
using adEvents.Domain.Enums;

namespace adEvents.Application.Services;

public class EventService(IEventRepository events, IUnitOfWork uow) : IEventService
{
    public async Task<List<EventResponse>> ListAsync(bool isParticipant)
    {
        var list = await events.ListAsync(publishedOnly: isParticipant);
        return list.Select(e => e.ToResponse()).ToList();
    }

    public async Task<EventResponse> GetAsync(int id, bool isParticipant)
    {
        var ev = await Load(id);
        if (isParticipant && ev.Status != EventStatus.Published)
            throw new NotFoundException("Event not found.");
        return ev.ToResponse();
    }

    public async Task<EventResponse> CreateAsync(CreateEventRequest request, string organiserId)
    {
        Validate(request.Title, request.Venue, request.StartsAtUtc, request.Capacity);
        await EnsureCategory(request.CategoryId);

        var ev = new Event
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim() ?? "",
            Venue = request.Venue.Trim(),
            StartsAtUtc = request.StartsAtUtc.ToUniversalTime(),
            Capacity = request.Capacity,
            CategoryId = request.CategoryId,
            OrganiserId = organiserId
        };

        events.Add(ev);
        await uow.SaveChangesAsync();
        return (await Load(ev.Id)).ToResponse();
    }

    public async Task<EventResponse> UpdateAsync(int id, UpdateEventRequest request, string userId, bool isSuperAdmin)
    {
        var ev = await Load(id);
        EnsureOwner(ev, userId, isSuperAdmin);

        if (ev.Status is EventStatus.Cancelled or EventStatus.Completed)
            throw new DomainException($"A {ev.Status.ToString().ToLower()} event cannot be edited.");

        Validate(request.Title, request.Venue, request.StartsAtUtc, request.Capacity);
        await EnsureCategory(request.CategoryId);

        if (request.Capacity < ev.ConfirmedCount)
            throw new DomainException($"Capacity cannot be lower than the {ev.ConfirmedCount} seats already booked.");

        ev.Title = request.Title.Trim();
        ev.Description = request.Description?.Trim() ?? "";
        ev.Venue = request.Venue.Trim();
        ev.StartsAtUtc = request.StartsAtUtc.ToUniversalTime();
        ev.Capacity = request.Capacity;
        ev.CategoryId = request.CategoryId;

        await uow.SaveChangesAsync();
        return (await Load(ev.Id)).ToResponse();
    }

    public async Task<EventResponse> PublishAsync(int id, string userId, bool isSuperAdmin)
    {
        var ev = await Load(id);
        EnsureOwner(ev, userId, isSuperAdmin);
        ev.Publish();                       // the rules live in the Domain entity
        await uow.SaveChangesAsync();
        return ev.ToResponse();
    }

    public async Task<EventResponse> CancelAsync(int id, string userId, bool isSuperAdmin)
    {
        var ev = await Load(id);
        EnsureOwner(ev, userId, isSuperAdmin);
        ev.Cancel();
        await uow.SaveChangesAsync();
        return ev.ToResponse();
    }

    public Task<List<Category>> ListCategoriesAsync() => events.ListCategoriesAsync();

    // ---------- helpers ----------

    private async Task<Event> Load(int id) =>
        await events.GetByIdAsync(id) ?? throw new NotFoundException("Event not found.");

    private static void EnsureOwner(Event ev, string userId, bool isSuperAdmin)
    {
        if (!isSuperAdmin && ev.OrganiserId != userId)
            throw new ForbiddenException("You can only manage your own events.");
    }

    private async Task EnsureCategory(int categoryId)
    {
        if (!await events.CategoryExistsAsync(categoryId))
            throw new DomainException("Choose a valid category.");
    }

    private static void Validate(string title, string venue, DateTime startsAtUtc, int capacity)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title is required.");
        if (string.IsNullOrWhiteSpace(venue)) throw new DomainException("Venue is required.");
        if (startsAtUtc.ToUniversalTime() <= DateTime.UtcNow)
            throw new DomainException("The start time must be in the future.");
        if (capacity is < 1 or > 100000)
            throw new DomainException("Capacity must be between 1 and 100000.");
    }
}