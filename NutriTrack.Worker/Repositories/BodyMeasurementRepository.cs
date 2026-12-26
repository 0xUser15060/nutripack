using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories.IRepository;

namespace NutriTrack.Worker.Repositories;

public sealed class BodyMeasurementRepository : IBodyMeasurementRepository
{
    private readonly AppDbContext _db;

    public BodyMeasurementRepository(AppDbContext db) => _db = db;


    // Latest known weight before the end date.
    //
    //   SELECT weight_kg FROM BodyMeasurements
    //   WHERE user_id = @userId
    //     AND measured_at < @endUtc
    //   ORDER BY measured_at DESC   
    //   LIMIT 1;
    public Task<decimal?> GetLatestWeightAsync(Guid userId, DateTime endUtc, CancellationToken ct = default)
    {
        RepositoryHelpers.RequireUtc(endUtc);
        return _db.BodyMeasurements
            .Where(m => m.UserId == userId && m.MeasuredAtUtc < endUtc)
            .OrderByDescending(m => m.MeasuredAtUtc)
            .Select(m => (decimal?)m.WeightKg)
            .FirstOrDefaultAsync(ct);
    }


    // Latest recorded height before the end date.
    //
    //   SELECT height_cm FROM BodyMeasurements
    //   WHERE user_id = @userId
    //     AND height_cm IS NOT NULL
    //     AND measured_at < @endUtc
    //   ORDER BY measured_at DESC
    //   LIMIT 1;
    public Task<decimal?> GetLatestHeightAsync(Guid userId, DateTime endUtc, CancellationToken ct = default)
    {
        RepositoryHelpers.RequireUtc(endUtc);
        return _db.BodyMeasurements
            .Where(m => m.UserId == userId && m.HeightCm != null && m.MeasuredAtUtc < endUtc)
            .OrderByDescending(m => m.MeasuredAtUtc)
            .Select(m => m.HeightCm)
            .FirstOrDefaultAsync(ct);
    }


    // Latest weight measured within a date range.
    //
    //   SELECT weight_kg FROM BodyMeasurements
    //   WHERE user_id = @userId
    //     AND measured_at >= @startUtc   
    //     AND measured_at <  @endUtc     
    //   ORDER BY measured_at DESC
    //   LIMIT 1;
    public Task<decimal?> GetLatestWeightInRangeAsync(Guid userId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default)
    {
        RepositoryHelpers.RequireUtc(startUtc, endUtc);
        return _db.BodyMeasurements
            .Where(m => m.UserId == userId && m.MeasuredAtUtc >= startUtc && m.MeasuredAtUtc < endUtc)
            .OrderByDescending(m => m.MeasuredAtUtc)
            .Select(m => (decimal?)m.WeightKg)
            .FirstOrDefaultAsync(ct);
    }


    // All measurements for a user, from oldest to most recent.
    //
    //   SELECT * FROM BodyMeasurements
    //   WHERE user_id = @userId
    //   ORDER BY measured_at;
    public Task<List<BodyMeasurement>> GetHistoryAsync(Guid userId, CancellationToken ct = default)
        => _db.BodyMeasurements
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .OrderBy(m => m.MeasuredAtUtc)
            .ToListAsync(ct);


    // A specific measurement, only if it belongs to this user.
    //
    //   SELECT * FROM BodyMeasurements
    //   WHERE id = @measurementId
    //     AND user_id = @userId
    //   LIMIT 1;
    public Task<BodyMeasurement?> GetByIdAsync(Guid userId, Guid measurementId, CancellationToken ct = default)
        => _db.BodyMeasurements
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == measurementId && m.UserId == userId, ct);


    // Records a body measurement.
    //
    //   INSERT INTO BodyMeasurements (id, user_id, weight_kg, height_cm, measured_at)
    //   VALUES (@id, @userId, @weightKg, @heightCm, @measuredAt);
    public Task AddAsync(BodyMeasurement measurement, CancellationToken ct = default)
        => _db.InsertAsync([measurement], ct);


    // Deletes a measurement. Fails if a goal references it (ON DELETE RESTRICT).
    //
    //   DELETE FROM BodyMeasurements
    //   WHERE id = @measurementId
    //     AND user_id = @userId;
    public async Task<bool> DeleteAsync(Guid userId, Guid measurementId, CancellationToken ct = default)
        => await _db.BodyMeasurements
            .Where(m => m.Id == measurementId && m.UserId == userId)
            .ExecuteDeleteAsync(ct) == 1;
}