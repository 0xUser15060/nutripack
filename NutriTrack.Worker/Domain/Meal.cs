using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Domain;

public class Meal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DailyLogId { get; set; }
    public string RawText { get; set; } = string.Empty;
    public DateTime EatenAtUtc { get; set; } = DateTime.UtcNow;
    public FoodDataSource Source { get; set; } = FoodDataSource.Local;

    public DailyLog? DailyLog { get; set; }
    public List<MealItem> Items { get; set; } = new();
}
