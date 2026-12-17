using NutriTrack.Shared.Enums;
using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Services;

public readonly record struct CoachNotice(
    AlertCode Code,
    AlertSeverity Severity,
    string Title,
    string Message
);

public static class CoachRules
{
    public const int PostWorkoutGraceMinutes = 45;

    public static List<CoachNotice> Evaluate(Goal goal, DailyLog? log, DateTime utcNow)
    {
        var notices = new List<CoachNotice>();
        List<MealItem> items = log?.Meals.SelectMany(meal => meal.Items).ToList() ?? [];
        int kcalIn = items.Sum(item => item.Kcal);
        double protein = items.Sum(item => item.ProteinGrams);

        if (goal.TargetProteinGrams > 0 && protein >= goal.TargetProteinGrams)
        {
            notices.Add(new CoachNotice(
                AlertCode.ProteinGoalReached,
                AlertSeverity.Info,
                "Protein goal reached",
                "You reached today's protein target."));
        }

        if (goal.TargetKcal > 0 && kcalIn >= goal.TargetKcal)
        {
            notices.Add(new CoachNotice(
                AlertCode.CalorieCeiling,
                AlertSeverity.Warning,
                "Calorie ceiling",
                "You reached today's calorie target."));
        }

        if (log is not null && NeedsPostWorkoutMeal(log, utcNow))
        {
            notices.Add(new CoachNotice(
                AlertCode.PostWorkoutMeal,
                AlertSeverity.Warning,
                "Post-workout meal",
                "A workout ended 45 minutes ago and no meal was logged after it started."));
        }

        return notices;
    }

    private static bool NeedsPostWorkoutMeal(DailyLog log, DateTime utcNow)
    {
        foreach (Workout workout in log.Workouts)
        {
            DateTime endedAt = workout.StartedAtUtc.AddMinutes(workout.DurationMin);
            if (utcNow < endedAt.AddMinutes(PostWorkoutGraceMinutes))
                continue;

            bool mealAfterStart = log.Meals.Any(meal => meal.EatenAtUtc >= workout.StartedAtUtc);
            if (!mealAfterStart)
                return true;
        }

        return false;
    }
}
