using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Domain;

public class Goal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid BodyMeasurementId { get; set; }

    public ActivityLevel ActivityLevel { get; set; }
    public GoalType GoalType { get; set; }
    public decimal TargetWeightKg { get; set; }

    public int TargetKcal { get; set; }
    public decimal TargetProteinGrams { get; set; }
    public decimal TargetCarbsGrams { get; set; }
    public decimal TargetFatsGrams { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
