using NutriTrack.Shared.Dtos;

namespace NutriTrack.Worker.Abstractions;

public interface ICoachNotifier
{
    Task PublishAsync(Guid userId, NotificationAlertOutput alert, CancellationToken ct = default);
}
