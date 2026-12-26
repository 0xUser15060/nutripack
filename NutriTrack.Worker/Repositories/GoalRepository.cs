using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories.IRepository;

namespace NutriTrack.Worker.Repositories;

public sealed class GoalRepository : IGoalRepository
{
    private readonly AppDbContext _db;

    public GoalRepository(AppDbContext db) => _db = db;


    // Active goal for a user.
    //
    //   SELECT * FROM Goals
    //   WHERE user_id = @userId
    //     AND is_active = 1
    //   LIMIT 1;
    public Task<Goal?> GetActiveAsync(Guid userId, CancellationToken ct = default)
        => _db.Goals
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.UserId == userId && g.IsActive, ct);


    // All goals for a user, from most recent to oldest.
    //
    //   SELECT * FROM Goals
    //   WHERE user_id = @userId
    //   ORDER BY created_at DESC;
    public Task<List<Goal>> GetHistoryAsync(Guid userId, CancellationToken ct = default)
        => _db.Goals
            .AsNoTracking()
            .Where(g => g.UserId == userId)
            .OrderByDescending(g => g.CreatedAtUtc)
            .ToListAsync(ct);


    // Checks whether any goal references this measurement.
    //
    //   SELECT EXISTS (
    //       SELECT 1 FROM Goals WHERE body_measurement_id = @measurementId
    //   );
    public Task<bool> ExistsForMeasurementAsync(Guid measurementId, CancellationToken ct = default)
        => _db.Goals.AnyAsync(g => g.BodyMeasurementId == measurementId, ct);


    // Deactivates the currently active goal for a user.
    //
    //   UPDATE Goals
    //   SET is_active = 0
    //   WHERE user_id = @userId
    //     AND is_active = 1;
    public Task DeactivateActiveAsync(Guid userId, CancellationToken ct = default)
        => _db.Goals
            .Where(g => g.UserId == userId && g.IsActive)
            .ExecuteUpdateAsync(set => set.SetProperty(g => g.IsActive, false), ct);


    // Adds a new active goal.
    //
    //   INSERT INTO Goals (id, user_id, body_measurement_id, goal, activity,
    //                      target_weight_kg, target_kcal, target_protein_g,
    //                      target_carbs_g, target_fats_g, is_active, created_at)
    //   VALUES (@id, @userId, @bodyMeasurementId, @goal, @activity,
    //           @targetWeightKg, @targetKcal, @targetProtein,
    //           @targetCarbs, @targetFats, 1, @createdAt);
    public Task AddAsync(Goal goal, CancellationToken ct = default)
    {
        goal.IsActive = true;
        return _db.InsertAsync([goal], ct);
    }
}