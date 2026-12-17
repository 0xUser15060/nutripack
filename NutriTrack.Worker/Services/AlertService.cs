using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Repositories;

namespace NutriTrack.Worker.Services;

public sealed class AlertService : IAlertService
{
    private readonly JournalRepository _journal;

    public AlertService(JournalRepository journal) => _journal = journal;

    public async Task<bool> MarkAlertAsReadAsync(Guid userId, Guid alertId, CancellationToken ct = default)
    {
        var alert = await _journal.GetAlertForUserAsync(userId, alertId, ct);
        if (alert is null)
            return false;

        alert.IsRead = true;
        await _journal.SaveChangesAsync(ct);
        return true;
    }
}
