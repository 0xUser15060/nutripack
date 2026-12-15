namespace NutriTrack.Shared.Enums;

public enum BiologicalSex
{
    Male,
    Female
}

public enum ActivityLevel
{
    Sedentary,
    Low,
    Moderate,
    High,
    VeryHigh
}

public enum GoalType
{
    Lose,
    Maintain,
    Gain
}

public enum FoodDataSource
{
    Ai,
    Local,
    Manual
}

public enum AlertSeverity
{
    Info,
    Warning,
    Critical
}

public enum AlertCode
{
    ProteinGoalReached,
    CalorieCeiling,
    PostWorkoutMeal,
    ItemsNeedReview
}
