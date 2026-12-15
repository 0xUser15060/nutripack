using NutriTrack.Shared.Enums;

namespace NutriTrack.Shared.Dtos;

public record MarkAlertReadInput(
    Guid AlertID
);

public record NotificationAlertOutput(
    Guid ID,
    DateOnly LogDate,
    AlertCode Code,
    string Title,
    string Message,
    AlertSeverity Severity,
    bool IsRead,
    DateTime CreatedAtUtc
);

public record DailySummaryOutput(
    DateOnly LogDate,
    int KcalIn,
    int KcalOut,
    int KcalRemaining,
    int KcalNet,
    double TotalProteinGrams,
    double TotalCarbsGrams,
    double TotalFatsGrams,
    List<MealOutput> Meals,
    List<WorkoutOutput> Workouts,
    List<NotificationAlertOutput> UnreadAlerts
);
