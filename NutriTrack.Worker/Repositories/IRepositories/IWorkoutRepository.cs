using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories.IRepository;

public interface IWorkoutRepository
{
    Task<List<Workout>> GetByRangeAsync(Guid userId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default);
    Task<Workout?> GetByIdAsync(Guid userId, Guid workoutId, CancellationToken ct = default);
    Task AddAsync(Workout workout, CancellationToken ct = default);
    Task<bool> UpdateAsync(Workout workout, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid userId, Guid workoutId, CancellationToken ct = default);
}