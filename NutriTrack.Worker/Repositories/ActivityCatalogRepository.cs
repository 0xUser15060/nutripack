using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories.IRepository;

namespace NutriTrack.Worker.Repositories;

public sealed class ActivityCatalogRepository : IActivityCatalogRepository
{
    private readonly AppDbContext _db;

    public ActivityCatalogRepository(AppDbContext db) => _db = db;


    // Lists all activities, sorted by label.
    //
    //   SELECT * FROM ActivityCatalogs
    //   ORDER BY label;
    public Task<List<ActivityCatalog>> ListAsync(CancellationToken ct = default)
        => _db.ActivityCatalogs.AsNoTracking().OrderBy(a => a.Label).ToListAsync(ct);


    // Retrieves an activity by its ID.
    //
    //   SELECT * FROM ActivityCatalogs
    //   WHERE id = @activityId
    //   LIMIT 1;
    public Task<ActivityCatalog?> GetByIdAsync(Guid activityId, CancellationToken ct = default)
        => _db.ActivityCatalogs.AsNoTracking().FirstOrDefaultAsync(a => a.Id == activityId, ct);


    // Retrieves an activity by its code.
    //
    //   SELECT * FROM ActivityCatalogs
    //   WHERE code = @code
    //   LIMIT 1;
    public Task<ActivityCatalog?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        string normalized = RepositoryHelpers.Normalize(code);
        return _db.ActivityCatalogs.AsNoTracking().FirstOrDefaultAsync(a => a.Code == normalized, ct);
    }


    // Adds an activity to the catalog.
    //
    //   INSERT INTO ActivityCatalogs (id, code, label, met)
    //   VALUES (@id, @code, @label, @met);
    public Task AddAsync(ActivityCatalog activity, CancellationToken ct = default)
    {
        activity.Code = RepositoryHelpers.Normalize(activity.Code);
        return _db.InsertAsync([activity], ct);
    }


    // Updates an activity.
    //
    //   UPDATE ActivityCatalogs
    //   SET code = @code,
    //       label = @label,
    //       met = @met
    //   WHERE id = @id;
    public async Task<bool> UpdateAsync(ActivityCatalog activity, CancellationToken ct = default)
    {
        activity.Code = RepositoryHelpers.Normalize(activity.Code);
        return await _db.ActivityCatalogs
            .Where(a => a.Id == activity.Id)
            .ExecuteUpdateAsync(set => set
                .SetProperty(a => a.Code, activity.Code)
                .SetProperty(a => a.Label, activity.Label)
                .SetProperty(a => a.Met, activity.Met), ct) == 1;
    }


    // Deletes an activity. Sessions keep it without the link (ON DELETE SET NULL).
    //
    //   DELETE FROM ActivityCatalogs
    //   WHERE id = @activityId;
    public async Task<bool> DeleteAsync(Guid activityId, CancellationToken ct = default)
        => await _db.ActivityCatalogs.Where(a => a.Id == activityId).ExecuteDeleteAsync(ct) == 1;
}