using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories.IRepository;

namespace NutriTrack.Worker.Repositories;

public sealed class DailySummaryRepository : IDailySummaryRepository
{
    private readonly AppDbContext _db;

    public DailySummaryRepository(AppDbContext db) => _db = db;


    // Latest theoretical weight calculated before this date.
    //
    //   SELECT log_date, theoretical_weight_kg FROM DailySummaries
    //   WHERE user_id = @userId
    //     AND log_date < @logDate
    //   ORDER BY log_date DESC
    //   LIMIT 1;
    public Task<TheoreticalWeight?> GetLatestTheoreticalWeightAsync(Guid userId, DateOnly logDate, CancellationToken ct = default)
        => _db.DailySummaries
            .Where(s => s.UserId == userId && s.LogDate < logDate)
            .OrderByDescending(s => s.LogDate)
            .Select(s => new TheoreticalWeight(s.LogDate, s.TheoreticalWeightKg))
            .FirstOrDefaultAsync(ct);



    // Last closed date.
    //
    //   SELECT log_date FROM DailySummaries
    //   WHERE user_id = @userId
    //   ORDER BY log_date DESC
    //   LIMIT 1;
    public Task<DateOnly?> GetLastClosedDateAsync(Guid userId, CancellationToken ct = default)
        => _db.DailySummaries
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.LogDate)
            .Select(s => (DateOnly?)s.LogDate)
            .FirstOrDefaultAsync(ct);


    // Checks whether this day is already closed.
    //
    //   SELECT EXISTS (
    //       SELECT 1 FROM DailySummaries
    //       WHERE user_id = @userId AND log_date = @logDate
    //   );
    public Task<bool> ExistsAsync(Guid userId, DateOnly logDate, CancellationToken ct = default)
        => _db.DailySummaries.AnyAsync(s => s.UserId == userId && s.LogDate == logDate, ct);


    // Retrieves the summary for a specific date.
    //
    //   SELECT * FROM DailySummaries
    //   WHERE user_id = @userId
    //     AND log_date = @logDate
    //   LIMIT 1;
    public Task<DailySummary?> GetByDateAsync(Guid userId, DateOnly logDate, CancellationToken ct = default)
        => _db.DailySummaries.AsNoTracking().FirstOrDefaultAsync(s => s.UserId == userId && s.LogDate == logDate, ct);


    // Retrieves summaries starting from a given date, in chronological order.
    //
    //   SELECT * FROM DailySummaries
    //   WHERE user_id = @userId
    //     AND log_date >= @fromDate
    //   ORDER BY log_date;
    public Task<List<DailySummary>> GetFromAsync(Guid userId, DateOnly fromDate, CancellationToken ct = default)
        => _db.DailySummaries
            .AsNoTracking()
            .Where(s => s.UserId == userId && s.LogDate >= fromDate)
            .OrderBy(s => s.LogDate)
            .ToListAsync(ct);


    // Closes a day unless it is already closed.
    //
    //   INSERT INTO DailySummaries (id, user_id, log_date, weight_kg, theoretical_weight_kg,
    //                               target_kcal, calories_in, protein_g, carbs_g, fats_g,
    //                               sport_duration_min, sport_kcal_burned, tdee_kcal,
    //                               deficit_kcal, created_at)
    //   VALUES (@id, @userId, @logDate, @weightKg, @theoreticalWeightKg,
    //           @targetKcal, @caloriesIn, @protein, @carbs, @fats,
    //           @sportDuration, @sportKcal, @tdee,
    //           @deficit, @createdAt)
    //   ON CONFLICT (user_id, log_date) DO NOTHING;   
    //
    // Returns true if the summary was inserted.
    public async Task<bool> TryAddAsync(DailySummary summary, CancellationToken ct = default)
    {
        int inserted = await _db.Database.ExecuteSqlAsync($"""
            INSERT INTO DailySummaries (
                id, user_id, log_date, weight_kg, theoretical_weight_kg,
                target_kcal, calories_in, protein_g, carbs_g, fats_g,
                sport_duration_min, sport_kcal_burned, tdee_kcal, deficit_kcal, created_at
            ) VALUES (
                {summary.Id}, {summary.UserId}, {summary.LogDate}, {(double?)summary.WeightKg}, {(double)summary.TheoreticalWeightKg},
                {summary.TargetKcal}, {summary.CaloriesIn}, {(double)summary.ProteinGrams}, {(double)summary.CarbsGrams}, {(double)summary.FatsGrams},
                {summary.SportDurationMin}, {summary.SportKcalBurned}, {summary.TdeeKcal}, {summary.DeficitKcal}, {RepositoryHelpers.ToSql(summary.CreatedAtUtc)}
            )
            ON CONFLICT (user_id, log_date) DO NOTHING
            """, ct);
        return inserted == 1;
    }
}