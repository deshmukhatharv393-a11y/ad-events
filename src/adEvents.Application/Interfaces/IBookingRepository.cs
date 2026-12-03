using adEvents.Application.DTOs;
using adEvents.Domain.Entities;

namespace adEvents.Application.Interfaces;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int id);
    Task<List<Booking>> ListForUserAsync(string userId);
    Task<List<EventBookingResponse>> ListForEventAsync(int eventId);
    Task<bool> HasActiveBookingAsync(int eventId, string userId);
    Task<int> CountConfirmedAsync(int eventId);
    void Add(Booking booking);
}
