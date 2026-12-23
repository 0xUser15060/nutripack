namespace NutriTrack.Worker.Domain;

public class Workout
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid? ActivityId { get; set; }
    public string Label { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public int DurationMin { get; set; }

    public decimal Met { get; set; }
    public decimal WeightKgUsed { get; set; }
    public int KcalBurned { get; set; }
}
