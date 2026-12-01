using adEvents.Domain.Entities;
using adEvents.Application.DTOs;

namespace adEvents.Application.Interfaces;

public interface IEventService
{
    Task<List<EventResponse>> ListAsync(bool isParticipant);
    Task<EventResponse> GetAsync(int id, bool isParticipant);
    Task<EventResponse> CreateAsync(CreateEventRequest request, string organiserId);
    Task<EventResponse> UpdateAsync(int id, UpdateEventRequest request, string userId, bool isSuperAdmin);
    Task<EventResponse> PublishAsync(int id, string userId, bool isSuperAdmin);
    Task<EventResponse> CancelAsync(int id, string userId, bool isSuperAdmin);
    Task<List<Category>> ListCategoriesAsync();
}