using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories.IRepository;

public interface IFoodReferenceRepository
{
    Task<List<FoodReference>> SearchAsync(string term, CancellationToken ct = default);
    Task<FoodReference?> GetByIdAsync(Guid foodId, CancellationToken ct = default);
    Task<FoodReference?> GetByCanonicalNameAsync(string canonicalName, CancellationToken ct = default);
    Task AddAsync(FoodReference food, CancellationToken ct = default);
    Task<bool> UpdateAsync(FoodReference food, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid foodId, CancellationToken ct = default);
}
