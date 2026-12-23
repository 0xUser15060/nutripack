namespace NutriTrack.Worker.Domain;

public class Meal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public DateTime EatenAtUtc { get; set; } = DateTime.UtcNow;
}
