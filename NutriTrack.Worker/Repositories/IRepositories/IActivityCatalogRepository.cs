using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories.IRepository;

public interface IActivityCatalogRepository
{
    Task<List<ActivityCatalog>> ListAsync(CancellationToken ct = default);
    Task<ActivityCatalog?> GetByIdAsync(Guid activityId, CancellationToken ct = default);
    Task<ActivityCatalog?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task AddAsync(ActivityCatalog activity, CancellationToken ct = default);
    Task<bool> UpdateAsync(ActivityCatalog activity, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid activityId, CancellationToken ct = default);
}
