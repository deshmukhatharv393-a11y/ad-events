namespace adEvents.Application.Interfaces;

public interface INotificationService
{
    Task NotifyAsync(string userId, string message);
}
