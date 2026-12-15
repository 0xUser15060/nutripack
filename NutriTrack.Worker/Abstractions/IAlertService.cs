using NutriTrack.Shared.Dtos;

namespace NutriTrack.Worker.Abstractions;

public interface IAlertService
{
    Task<bool> MarkAlertAsReadAsync(Guid userId, Guid alertId, CancellationToken ct = default);
}
