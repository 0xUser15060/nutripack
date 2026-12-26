using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories.IRepository;

public interface IMealItemRepository
{
    Task<List<MealItem>> GetByMealIdAsync(Guid mealId, CancellationToken ct = default);
    Task<MealItem?> GetByIdAsync(Guid userId, Guid itemId, CancellationToken ct = default);
    Task AddAsync(MealItem item, CancellationToken ct = default);
    Task AddRangeAsync(IReadOnlyCollection<MealItem> items, CancellationToken ct = default);
    Task<bool> UpdateAsync(Guid userId, MealItem item, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid userId, Guid itemId, CancellationToken ct = default);
}