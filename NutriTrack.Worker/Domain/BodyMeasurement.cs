namespace NutriTrack.Worker.Domain;

public class BodyMeasurement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public DateTime MeasuredAtUtc { get; set; } = DateTime.UtcNow;
    public double WeightKg { get; set; }

    public User? User { get; set; }
}
