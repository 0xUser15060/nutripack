using NutriTrack.Shared.Enums;

namespace NutriTrack.Shared.Dtos;

public record UpdateProfileInput(
    string DisplayName,
    BiologicalSex Sex,
    DateOnly BirthDate,
    double WeightKg,
    double HeightCm,
    ActivityLevel ActivityLevel,
    GoalType GoalType,
    double TargetWeightKg
);

public record UserProfileOutput(
    Guid ID,
    string DisplayName,
    BiologicalSex Sex,
    DateOnly BirthDate,
    int CurrentAge,
    double CurrentWeightKg,
    double HeightCm,
    ActivityLevel ActivityLevel,
    GoalType GoalType
);

public record GoalSnapshotOutput(
    Guid ID,
    BiologicalSex SexSnapshot,
    int AgeSnapshot,
    double WeightKgSnapshot,
    double HeightCmSnapshot,
    ActivityLevel ActivityLevel,
    GoalType GoalType,
    double TargetWeightKg,
    int Bmr,
    int Tdee,
    double ActivityFactor,
    int CalorieDelta,
    int TargetKcal,
    double TargetProteinGrams,
    double TargetCarbsGrams,
    double TargetFatsGrams,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record WeightPointOutput(
    DateTime MeasuredAtUtc,
    double WeightKg
);

public record ProfileOutput(
    UserProfileOutput User,
    GoalSnapshotOutput ActiveGoal,
    List<WeightPointOutput> Weights
);
