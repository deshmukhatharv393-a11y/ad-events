using adEvents.Application.DTOs;

namespace adEvents.Application.Interfaces;

public interface IBookingService
{
    Task<BookingResponse> BookAsync(int eventId, string userId);
    Task<BookingResponse> CancelAsync(int bookingId, string userId);
    Task<List<BookingResponse>> MineAsync(string userId);
    Task<List<EventBookingResponse>> ForEventAsync(int eventId, string userId, bool isSuperAdmin);
}
