namespace NutriTrack.Worker.Domain;

public class DailySummary
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public DateOnly LogDate { get; set; }

    public decimal? WeightKg { get; set; }
    public decimal TheoreticalWeightKg { get; set; }

    public int TargetKcal { get; set; }
    public int CaloriesIn { get; set; }
    public decimal ProteinGrams { get; set; }
    public decimal CarbsGrams { get; set; }
    public decimal FatsGrams { get; set; }

    public int SportDurationMin { get; set; }
    public int SportKcalBurned { get; set; }

    public int TdeeKcal { get; set; }
    public int DeficitKcal { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
