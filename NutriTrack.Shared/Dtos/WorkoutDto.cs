namespace NutriTrack.Shared.Dtos;

public record AddWorkoutInput(
    string ActivityCode,
    string? CustomLabel,
    DateTime? StartedAtUtc,
    int DurationMin
);

public record DeleteWorkoutInput(
    Guid WorkoutID
);

public record WorkoutOutput(
    Guid ID,
    string ActivityCode,
    string Label,
    DateTime StartedAtUtc,
    int DurationMin,
    double Met,
    double WeightKgUsed,
    int KcalBurned
);

public record ActivityCatalogOutput(
    Guid ID,
    string Code,
    string Label,
    double Met
);