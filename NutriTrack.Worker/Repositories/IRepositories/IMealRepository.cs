using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories.IRepository;

public interface IMealRepository
{
    Task<List<Meal>> GetByRangeAsync(Guid userId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default);
    Task<Meal?> GetByIdAsync(Guid userId, Guid mealId, CancellationToken ct = default);
    Task AddAsync(Meal meal, CancellationToken ct = default);
    Task<bool> UpdateAsync(Meal meal, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid userId, Guid mealId, CancellationToken ct = default);
}