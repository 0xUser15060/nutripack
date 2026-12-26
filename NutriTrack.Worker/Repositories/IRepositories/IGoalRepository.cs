using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories.IRepository;

public interface IGoalRepository
{
    Task<Goal?> GetActiveAsync(Guid userId, CancellationToken ct = default);
    Task<List<Goal>> GetHistoryAsync(Guid userId, CancellationToken ct = default);
    Task<bool> ExistsForMeasurementAsync(Guid measurementId, CancellationToken ct = default);
    Task DeactivateActiveAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(Goal goal, CancellationToken ct = default);
}