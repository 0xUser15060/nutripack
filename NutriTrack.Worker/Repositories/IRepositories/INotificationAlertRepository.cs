using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories.IRepository;

public interface INotificationAlertRepository
{
    Task<bool> TryAddAsync(NotificationAlert alert, CancellationToken ct = default);
    Task<List<NotificationAlert>> GetUnreadAsync(Guid userId, CancellationToken ct = default);
    Task<bool> MarkAsReadAsync(Guid userId, Guid alertId, CancellationToken ct = default);
}
