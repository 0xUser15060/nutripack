using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories.IRepository;

namespace NutriTrack.Worker.Repositories;

public sealed class WorkoutRepository : IWorkoutRepository
{
    private readonly AppDbContext _db;

    public WorkoutRepository(AppDbContext db) => _db = db;


    // Workouts within a date range, in chronological order.
    //
    //   SELECT * FROM Workouts
    //   WHERE user_id = @userId
    //     AND started_at >= @startUtc
    //     AND started_at <  @endUtc
    //   ORDER BY started_at;
    public Task<List<Workout>> GetByRangeAsync(Guid userId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default)
    {
        RepositoryHelpers.RequireUtc(startUtc, endUtc);
        return _db.Workouts
            .AsNoTracking()
            .Where(w => w.UserId == userId && w.StartedAtUtc >= startUtc && w.StartedAtUtc < endUtc)
            .OrderBy(w => w.StartedAtUtc)
            .ToListAsync(ct);
    }


    // A specific workout, only if it belongs to this user.
    //
    //   SELECT * FROM Workouts
    //   WHERE id = @workoutId
    //     AND user_id = @userId
    //   LIMIT 1;
    public Task<Workout?> GetByIdAsync(Guid userId, Guid workoutId, CancellationToken ct = default)
        => _db.Workouts.AsNoTracking().FirstOrDefaultAsync(w => w.Id == workoutId && w.UserId == userId, ct);


    // Records a workout.
    //
    //   INSERT INTO Workouts (id, user_id, activity_id, label, started_at,
    //                         duration_min, met, weight_kg_used, kcal_burned)
    //   VALUES (@id, @userId, @activityId, @label, @startedAt,
    //           @durationMin, @met, @weightKgUsed, @kcalBurned);
    public Task AddAsync(Workout workout, CancellationToken ct = default)
        => _db.InsertAsync([workout], ct);


    // Updates a workout.
    //
    //   UPDATE Workouts
    //   SET activity_id = @activityId,
    //       label = @label,
    //       started_at = @startedAt,
    //       duration_min = @durationMin,
    //       met = @met,
    //       weight_kg_used = @weightKgUsed,
    //       kcal_burned = @kcalBurned
    //   WHERE id = @id
    //     AND user_id = @userId;
    public async Task<bool> UpdateAsync(Workout workout, CancellationToken ct = default)
        => await _db.Workouts
            .Where(w => w.Id == workout.Id && w.UserId == workout.UserId)
            .ExecuteUpdateAsync(set => set
                .SetProperty(w => w.ActivityId, workout.ActivityId)
                .SetProperty(w => w.Label, workout.Label)
                .SetProperty(w => w.StartedAtUtc, workout.StartedAtUtc)
                .SetProperty(w => w.DurationMin, workout.DurationMin)
                .SetProperty(w => w.Met, workout.Met)
                .SetProperty(w => w.WeightKgUsed, workout.WeightKgUsed)
                .SetProperty(w => w.KcalBurned, workout.KcalBurned), ct) == 1;


    // Deletes a workout.
    //
    //   DELETE FROM Workouts
    //   WHERE id = @workoutId
    //     AND user_id = @userId;
    public async Task<bool> DeleteAsync(Guid userId, Guid workoutId, CancellationToken ct = default)
        => await _db.Workouts.Where(w => w.Id == workoutId && w.UserId == userId).ExecuteDeleteAsync(ct) == 1;
}