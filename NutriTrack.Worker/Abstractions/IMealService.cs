using NutriTrack.Shared.Dtos;

namespace NutriTrack.Worker.Abstractions;

public interface IMealService
{
    Task<MealOutput> AddMealAsync(Guid userId, AddMealInput input, CancellationToken ct = default);
    Task<MealItemOutput?> UpdateMealItemAsync(Guid userId, Guid itemId, UpdateMealItemInput input, CancellationToken ct = default);
    Task<bool> DeleteMealItemAsync(Guid userId, Guid itemId, CancellationToken ct = default);
    Task<bool> DeleteMealAsync(Guid userId, Guid mealId, CancellationToken ct = default);
}
