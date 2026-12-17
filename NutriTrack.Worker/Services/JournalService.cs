using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Utils;

namespace NutriTrack.Worker.Services;

public sealed class JournalService : IJournalService
{
    private readonly UserRepository _users;
    private readonly JournalRepository _journal;

    public JournalService(UserRepository users, JournalRepository journal)
    {
        _users = users;
        _journal = journal;
    }

    public async Task<DailySummaryOutput?> GetDailySummaryAsync(Guid userId, DateOnly? date, CancellationToken ct = default)
    {
        User? user = await _users.GetByIdAsync(userId, ct);
        if (user is null)
            return null;

        DateOnly logDate = date ?? Clock.Today(user.TimeZoneId);
        DailyLog? log = await _journal.GetDailyLogAsync(user.Id, logDate, ct);
        Goal? goal = await _users.GetActiveGoalAsync(user.Id, ct);
        List<NotificationAlert> alerts = await _journal.GetUnreadAlertsAsync(user.Id, logDate, ct);

        List<MealOutput> meals = log is null
            ? []
            : log.Meals
                .OrderBy(meal => meal.EatenAtUtc)
                .Select(ToMealOutput)
                .ToList();

        List<WorkoutOutput> workouts = log is null
            ? []
            : log.Workouts
                .OrderBy(workout => workout.StartedAtUtc)
                .Select(ToWorkoutOutput)
                .ToList();

        int kcalIn = meals.Sum(meal => meal.TotalKcal);
        int kcalOut = workouts.Sum(workout => workout.KcalBurned);
        int targetKcal = goal?.TargetKcal ?? 0;

        return new DailySummaryOutput(
            logDate,
            kcalIn,
            kcalOut,
            targetKcal - kcalIn,
            kcalIn - kcalOut,
            meals.Sum(meal => meal.TotalProteinGrams),
            meals.Sum(meal => meal.TotalCarbsGrams),
            meals.Sum(meal => meal.TotalFatsGrams),
            meals,
            workouts,
            alerts.Select(ToAlertOutput).ToList());
    }

    private static MealOutput ToMealOutput(Meal meal)
    {
        List<MealItemOutput> items = meal.Items.Select(ToItemOutput).ToList();
        return new MealOutput(
            meal.Id,
            meal.EatenAtUtc,
            items.Sum(item => item.Kcal),
            items.Sum(item => item.ProteinGrams),
            items.Sum(item => item.CarbsGrams),
            items.Sum(item => item.FatsGrams),
            items);
    }

    private static MealItemOutput ToItemOutput(MealItem item)
        => new(
            item.Id,
            item.FoodReferenceId,
            item.DisplayName,
            item.Grams,
            item.Kcal,
            item.ProteinGrams,
            item.CarbsGrams,
            item.FatsGrams,
            item.Source);

    private static WorkoutOutput ToWorkoutOutput(Workout workout)
        => new(
            workout.Id,
            workout.ActivityCode,
            workout.Label,
            workout.StartedAtUtc,
            workout.DurationMin,
            workout.Met,
            workout.WeightKgUsed,
            workout.KcalBurned);

    private static NotificationAlertOutput ToAlertOutput(NotificationAlert alert)
        => new(
            alert.Id,
            alert.LogDate,
            alert.Code,
            alert.Title,
            alert.Message,
            alert.Severity,
            alert.IsRead,
            alert.CreatedAtUtc);
}
