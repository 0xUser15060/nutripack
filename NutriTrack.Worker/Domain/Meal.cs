namespace NutriTrack.Worker.Domain;

public class Meal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DailyLogId { get; set; }
    public DateTime EatenAtUtc { get; set; } = DateTime.UtcNow;

    public DailyLog? DailyLog { get; set; }
    public List<MealItem> Items { get; set; } = new();
}
