using NutriTrack.Shared.Dtos;

namespace NutriTrack.Worker.Abstractions;

public interface IWorkoutService
{
    Task<List<ActivityCatalogOutput>> GetActivityCatalogAsync(CancellationToken ct = default);
    Task<WorkoutOutput> AddWorkoutAsync(Guid userId, AddWorkoutInput input, CancellationToken ct = default);
    Task<bool> DeleteWorkoutAsync(Guid userId, Guid workoutId, CancellationToken ct = default);
}
