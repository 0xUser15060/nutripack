using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Utils;

namespace NutriTrack.Worker.Services;

public sealed class WorkoutService : IWorkoutService
{
    private readonly UserRepository _users;
    private readonly CatalogRepository _catalog;
    private readonly JournalRepository _journal;

    public WorkoutService(UserRepository users, CatalogRepository catalog, JournalRepository journal)
    {
        _users = users;
        _catalog = catalog;
        _journal = journal;
    }

    public async Task<List<ActivityCatalogOutput>> GetActivityCatalogAsync(CancellationToken ct = default)
    {
        List<ActivityCatalog> activities = await _catalog.GetAllAsync(ct);
        return activities
            .Select(activity => new ActivityCatalogOutput(activity.Id, activity.Code, activity.Label, activity.Met))
            .ToList();
    }

    public async Task<WorkoutOutput> AddWorkoutAsync(Guid userId, AddWorkoutInput input, CancellationToken ct = default)
    {
        User? user = await _users.GetByIdAsync(userId, ct);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        ActivityCatalog? activity = await _catalog.GetByCodeAsync(input.ActivityCode.Trim(), ct);
        if (activity is null)
            throw new KeyNotFoundException("Activity not found.");

        BodyMeasurement? measurement = await _users.GetLatestMeasurementAsync(user.Id, ct);
        if (measurement is null)
            throw new KeyNotFoundException("Weight not found.");

        DateTime startedAt = NormalizeUtc(input.StartedAtUtc ?? DateTime.UtcNow);
        DateOnly logDate = Clock.ToLocalDate(startedAt, user.TimeZoneId);

        DailyLog? log = await _journal.GetDailyLogAsync(user.Id, logDate, ct);
        if (log is null)
        {
            log = new DailyLog { UserId = user.Id, LogDate = logDate };
            _journal.AddDailyLog(log);
        }

        string label = string.IsNullOrWhiteSpace(input.CustomLabel)
            ? activity.Label
            : input.CustomLabel.Trim();

        var workout = new Workout
        {
            DailyLogId = log.Id,
            ActivityCode = activity.Code,
            Label = label,
            StartedAtUtc = startedAt,
            DurationMin = input.DurationMin,
            Met = activity.Met,
            WeightKgUsed = measurement.WeightKg,
            KcalBurned = WorkoutEnergy.CalculateKcal(activity.Met, measurement.WeightKg, input.DurationMin)
        };
        _journal.AddWorkout(workout);
        await _journal.SaveChangesAsync(ct);
        return ToOutput(workout);
    }

    public async Task<bool> DeleteWorkoutAsync(Guid userId, Guid workoutId, CancellationToken ct = default)
    {
        Workout? workout = await _journal.GetWorkoutForUserAsync(userId, workoutId, ct);
        if (workout is null)
            return false;

        _journal.RemoveWorkout(workout);
        await _journal.SaveChangesAsync(ct);
        return true;
    }

    private static DateTime NormalizeUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }

    private static WorkoutOutput ToOutput(Workout workout)
        => new(
            workout.Id,
            workout.ActivityCode,
            workout.Label,
            workout.StartedAtUtc,
            workout.DurationMin,
            workout.Met,
            workout.WeightKgUsed,
            workout.KcalBurned);
}
