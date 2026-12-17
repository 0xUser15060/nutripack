using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Utils;

public readonly record struct MetabolicResult(
    int Bmr,
    int Tdee,
    double ActivityFactor,
    int CalorieDelta,
    int TargetKcal,
    double TargetProteinGrams,
    double TargetCarbsGrams,
    double TargetFatsGrams
);

public static class MetabolicCalculator
{
    private const int MaleMinKcal = 1500;
    private const int FemaleMinKcal = 1200;

    public static MetabolicResult Calculate(
        BiologicalSex sex,
        int age,
        double weightKg,
        double heightCm,
        ActivityLevel activityLevel,
        GoalType goalType)
    {
        double sexOffset = sex == BiologicalSex.Male ? 5.0 : -161.0;
        double rawBmr = (10.0 * weightKg) + (6.25 * heightCm) - (5.0 * age) + sexOffset;
        int bmr = (int)Math.Round(rawBmr, MidpointRounding.AwayFromZero);

        double activityFactor = activityLevel switch
        {
            ActivityLevel.Sedentary => 1.2,
            ActivityLevel.Low => 1.375,
            ActivityLevel.Moderate => 1.55,
            ActivityLevel.High => 1.725,
            ActivityLevel.VeryHigh => 1.9,
            _ => 1.55
        };

        int tdee = (int)Math.Round(bmr * activityFactor, MidpointRounding.AwayFromZero);

        int calorieDelta = goalType switch
        {
            GoalType.Lose => -500,
            GoalType.Maintain => 0,
            GoalType.Gain => 300,
            _ => 0
        };

        int floor = sex == BiologicalSex.Male ? MaleMinKcal : FemaleMinKcal;
        int targetKcal = Math.Max(floor, tdee + calorieDelta);

        double proteinPerKg = goalType switch
        {
            GoalType.Lose => 2.0,
            GoalType.Maintain => 1.6,
            GoalType.Gain => 1.8,
            _ => 1.6
        };

        double proteinGrams = Math.Round(weightKg * proteinPerKg, 1, MidpointRounding.AwayFromZero);
        double fatsGrams = Math.Round(weightKg * 0.8, 1, MidpointRounding.AwayFromZero);

        double remainingKcalForCarbs = Math.Max(0.0, targetKcal - (proteinGrams * 4.0) - (fatsGrams * 9.0));
        double carbsGrams = Math.Round(remainingKcalForCarbs / 4.0, 1, MidpointRounding.AwayFromZero);

        return new MetabolicResult(
            Bmr: bmr,
            Tdee: tdee,
            ActivityFactor: activityFactor,
            CalorieDelta: calorieDelta,
            TargetKcal: targetKcal,
            TargetProteinGrams: proteinGrams,
            TargetCarbsGrams: carbsGrams,
            TargetFatsGrams: fatsGrams);
    }
}
