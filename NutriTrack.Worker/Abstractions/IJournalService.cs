using NutriTrack.Shared.Dtos;

namespace NutriTrack.Worker.Abstractions;

public interface IJournalService
{
    Task<DailySummaryOutput?> GetDailySummaryAsync(Guid userId, DateOnly? date, CancellationToken ct = default);
}
