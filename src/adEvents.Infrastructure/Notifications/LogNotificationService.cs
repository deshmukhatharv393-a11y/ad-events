using adEvents.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace adEvents.Infrastructure.Notifications;

public class LogNotificationService(ILogger<LogNotificationService> logger) : INotificationService
{
    public Task NotifyAsync(string userId, string message)
    {
        logger.LogInformation("NOTIFICATION for user {UserId}: {Message}", userId, message);
        return Task.CompletedTask;
    }
}
