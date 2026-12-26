using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories.IRepository;

namespace NutriTrack.Worker.Repositories;

public sealed class MealRepository : IMealRepository
{
    private readonly AppDbContext _db;

    public MealRepository(AppDbContext db) => _db = db;


    // Meals within a date range, in chronological order.
    //
    //   SELECT * FROM Meals
    //   WHERE user_id = @userId
    //     AND eaten_at >= @startUtc
    //     AND eaten_at <  @endUtc
    //   ORDER BY eaten_at;
    public Task<List<Meal>> GetByRangeAsync(Guid userId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default)
    {
        RepositoryHelpers.RequireUtc(startUtc, endUtc);
        return _db.Meals
            .AsNoTracking()
            .Where(m => m.UserId == userId && m.EatenAtUtc >= startUtc && m.EatenAtUtc < endUtc)
            .OrderBy(m => m.EatenAtUtc)
            .ToListAsync(ct);
    }


    // A specific meal, only if it belongs to this user.
    //
    //   SELECT * FROM Meals
    //   WHERE id = @mealId
    //     AND user_id = @userId
    //   LIMIT 1;
    public Task<Meal?> GetByIdAsync(Guid userId, Guid mealId, CancellationToken ct = default)
        => _db.Meals.AsNoTracking().FirstOrDefaultAsync(m => m.Id == mealId && m.UserId == userId, ct);


    // Records a meal.
    //
    //   INSERT INTO Meals (id, user_id, eaten_at)
    //   VALUES (@id, @userId, @eatenAt);
    public Task AddAsync(Meal meal, CancellationToken ct = default)
        => _db.InsertAsync([meal], ct);


    // Updates the timestamp of a meal.
    //
    //   UPDATE Meals
    //   SET eaten_at = @eatenAt
    //   WHERE id = @id
    //     AND user_id = @userId;
    public async Task<bool> UpdateAsync(Meal meal, CancellationToken ct = default)
        => await _db.Meals
            .Where(m => m.Id == meal.Id && m.UserId == meal.UserId)
            .ExecuteUpdateAsync(set => set.SetProperty(m => m.EatenAtUtc, meal.EatenAtUtc), ct) == 1;


    // Deletes a meal. Its food items are also deleted (ON DELETE CASCADE).
    //
    //   DELETE FROM Meals
    //   WHERE id = @mealId
    //     AND user_id = @userId;
    public async Task<bool> DeleteAsync(Guid userId, Guid mealId, CancellationToken ct = default)
        => await _db.Meals.Where(m => m.Id == mealId && m.UserId == userId).ExecuteDeleteAsync(ct) == 1;
}