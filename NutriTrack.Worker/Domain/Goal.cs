using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Domain;

public class Goal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }

    public BiologicalSex SexSnapshot { get; set; }
    public int AgeSnapshot { get; set; }
    public double WeightKgSnapshot { get; set; }
    public double HeightCmSnapshot { get; set; }
    public ActivityLevel ActivityLevel { get; set; }
    public GoalType GoalType { get; set; }
    public double TargetWeightKg { get; set; }

    public int Bmr { get; set; }
    public int Tdee { get; set; }
    public double ActivityFactor { get; set; }
    public int CalorieDelta { get; set; }

    public int TargetKcal { get; set; }
    public double TargetProteinGrams { get; set; }
    public double TargetCarbsGrams { get; set; }
    public double TargetFatsGrams { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
}
