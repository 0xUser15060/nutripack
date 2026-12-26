using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories.IRepository;

public sealed record TheoreticalWeight(DateOnly LogDate, decimal WeightKg);

public interface IDailySummaryRepository
{
    Task<TheoreticalWeight?> GetLatestTheoreticalWeightAsync(Guid userId, DateOnly logDate, CancellationToken ct = default);
    Task<DateOnly?> GetLastClosedDateAsync(Guid userId, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid userId, DateOnly logDate, CancellationToken ct = default);
    Task<DailySummary?> GetByDateAsync(Guid userId, DateOnly logDate, CancellationToken ct = default);
    Task<List<DailySummary>> GetFromAsync(Guid userId, DateOnly fromDate, CancellationToken ct = default);
    Task<bool> TryAddAsync(DailySummary summary, CancellationToken ct = default);
}
