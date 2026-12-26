using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories.IRepository;

namespace NutriTrack.Worker.Repositories;

public sealed class FoodReferenceRepository : IFoodReferenceRepository
{
    private readonly AppDbContext _db;

    public FoodReferenceRepository(AppDbContext db) => _db = db;


    // Searches for up to 10 foods whose name contains the search term.
    //
    //   SELECT * FROM FoodReferences
    //   WHERE canonical_name LIKE @pattern ESCAPE '\'   -- @pattern = %term%
    //   ORDER BY canonical_name
    //   LIMIT 10;
    //
    // ESCAPE: a % or _ typed by the user is treated as a literal character.
    public Task<List<FoodReference>> SearchAsync(string term, CancellationToken ct = default)
    {
        string escaped = term.Trim().Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
        string pattern = $"%{escaped}%";
        return _db.FoodReferences
            .AsNoTracking()
            .Where(f => EF.Functions.Like(f.CanonicalName, pattern, @"\"))
            .OrderBy(f => f.CanonicalName)
            .Take(10)
            .ToListAsync(ct);
    }


    // Retrieves a catalog food by its ID.
    //
    //   SELECT * FROM FoodReferences
    //   WHERE id = @foodId
    //   LIMIT 1;
    public Task<FoodReference?> GetByIdAsync(Guid foodId, CancellationToken ct = default)
        => _db.FoodReferences.AsNoTracking().FirstOrDefaultAsync(f => f.Id == foodId, ct);


    // Retrieves a food by its exact name, case-insensitive.
    //
    //   SELECT * FROM FoodReferences
    //   WHERE canonical_name = @name
    //      OR lower(canonical_name) = @nameLower
    //   LIMIT 1;
    public Task<FoodReference?> GetByCanonicalNameAsync(string canonicalName, CancellationToken ct = default)
    {
        string trimmed = canonicalName.Trim();
        string normalized = RepositoryHelpers.Normalize(canonicalName);
        return _db.FoodReferences
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.CanonicalName == trimmed || f.CanonicalName.ToLower() == normalized, ct);
    }


    // Adds a food to the catalog.
    //
    //   INSERT INTO FoodReferences (id, canonical_name, kcal_per_100g,
    //                               protein_per_100g, carbs_per_100g, fats_per_100g)
    //   VALUES (@id, @canonicalName, @kcal, @protein, @carbs, @fats);
    public Task AddAsync(FoodReference food, CancellationToken ct = default)
    {
        food.CanonicalName = food.CanonicalName.Trim();
        return _db.InsertAsync([food], ct);
    }


    // Updates a food in the catalog.
    //
    //   UPDATE FoodReferences
    //   SET canonical_name = @canonicalName,
    //       kcal_per_100g = @kcal,
    //       protein_per_100g = @protein,
    //       carbs_per_100g = @carbs,
    //       fats_per_100g = @fats
    //   WHERE id = @id;
    public async Task<bool> UpdateAsync(FoodReference food, CancellationToken ct = default)
    {
        food.CanonicalName = food.CanonicalName.Trim();
        return await _db.FoodReferences
            .Where(f => f.Id == food.Id)
            .ExecuteUpdateAsync(set => set
                .SetProperty(f => f.CanonicalName, food.CanonicalName)
                .SetProperty(f => f.KcalPer100g, food.KcalPer100g)
                .SetProperty(f => f.ProteinPer100g, food.ProteinPer100g)
                .SetProperty(f => f.CarbsPer100g, food.CarbsPer100g)
                .SetProperty(f => f.FatsPer100g, food.FatsPer100g), ct) == 1;
    }


    // Deletes a food from the catalog. Meals keep it without the link (ON DELETE SET NULL).
    //
    //   DELETE FROM FoodReferences
    //   WHERE id = @foodId;
    public async Task<bool> DeleteAsync(Guid foodId, CancellationToken ct = default)
        => await _db.FoodReferences.Where(f => f.Id == foodId).ExecuteDeleteAsync(ct) == 1;
}