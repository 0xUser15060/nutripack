using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories;

public sealed class FoodRepository
{
    private readonly AppDbContext _db;

    public FoodRepository(AppDbContext db) => _db = db;

    public async Task<FoodReference?> FindByAliasAsync(string normalizedAlias, CancellationToken ct = default)
    {
        FoodAlias? alias = await _db.FoodAliases
            .Include(a => a.FoodReference)
            .FirstOrDefaultAsync(a => a.AliasNormalized == normalizedAlias, ct);

        return alias?.FoodReference;
    }

    public Task<FoodReference?> FindByCanonicalNameAsync(string canonicalName, CancellationToken ct = default)
        => _db.FoodReferences
            .Include(f => f.Aliases)
            .FirstOrDefaultAsync(f => f.CanonicalName == canonicalName, ct);

    public Task<FoodReference?> GetByIdAsync(Guid foodId, CancellationToken ct = default)
        => _db.FoodReferences
            .Include(f => f.Aliases)
            .FirstOrDefaultAsync(f => f.Id == foodId, ct);

    public Task<bool> AliasUsedByOtherAsync(Guid foodId, string normalizedAlias, CancellationToken ct = default)
        => _db.FoodAliases.AnyAsync(a => a.FoodReferenceId != foodId && a.AliasNormalized == normalizedAlias, ct);

    public Task<List<string>> ListOtherCanonicalNamesAsync(Guid foodId, CancellationToken ct = default)
        => _db.FoodReferences
            .Where(f => f.Id != foodId)
            .Select(f => f.CanonicalName)
            .ToListAsync(ct);

    public Task<List<FoodReference>> SearchAsync(string normalizedTerm, CancellationToken ct = default)
        => _db.FoodReferences
            .AsNoTracking()
            .Where(f =>
                f.CanonicalName.ToLower().Contains(normalizedTerm)
                || f.Aliases.Any(a => a.AliasNormalized.Contains(normalizedTerm)))
            .OrderBy(f => f.CanonicalName)
            .ToListAsync(ct);

    public void AddFoodReference(FoodReference food) => _db.FoodReferences.Add(food);
    public void AddFoodAlias(FoodAlias alias) => _db.FoodAliases.Add(alias);
    public void RemoveFoodReference(FoodReference food) => _db.FoodReferences.Remove(food);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
