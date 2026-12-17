using NutriTrack.Shared.Dtos;

namespace NutriTrack.Worker.Abstractions;

public readonly record struct FoodUpdateResult(FoodReferenceOutput? Food, bool Conflict);

public interface IFoodService
{
    Task<List<FoodReferenceOutput>> SearchAsync(string? query, CancellationToken ct = default);
    Task<FoodEstimateOutput?> EstimateAsync(string name, CancellationToken ct = default);
    Task<FoodUpdateResult> UpdateAsync(Guid foodId, UpdateFoodInput input, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid foodId, CancellationToken ct = default);
}
