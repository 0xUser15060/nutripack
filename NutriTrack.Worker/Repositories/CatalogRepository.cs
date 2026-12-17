using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories;

public sealed class CatalogRepository
{
    private readonly AppDbContext _db;

    public CatalogRepository(AppDbContext db) => _db = db;

    public Task<List<ActivityCatalog>> GetAllAsync(CancellationToken ct = default)
        => _db.ActivityCatalogs.AsNoTracking().OrderBy(a => a.Label).ToListAsync(ct);

    public Task<ActivityCatalog?> GetByCodeAsync(string code, CancellationToken ct = default)
        => _db.ActivityCatalogs.AsNoTracking().FirstOrDefaultAsync(a => a.Code == code, ct);
}
