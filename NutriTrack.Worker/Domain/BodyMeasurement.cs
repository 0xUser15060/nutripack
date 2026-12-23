namespace NutriTrack.Worker.Domain;

public class BodyMeasurement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public decimal WeightKg { get; set; }
    public decimal? HeightCm { get; set; }
    public DateTime MeasuredAtUtc { get; set; } = DateTime.UtcNow;
}
