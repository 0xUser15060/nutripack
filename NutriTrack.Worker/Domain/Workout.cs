namespace NutriTrack.Worker.Domain;

public class Workout
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DailyLogId { get; set; }
    public string ActivityCode { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public int DurationMin { get; set; }

    public double Met { get; set; }
    public double WeightKgUsed { get; set; }
    public int KcalBurned { get; set; }

    public DailyLog? DailyLog { get; set; }
}
