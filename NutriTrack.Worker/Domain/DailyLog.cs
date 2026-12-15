namespace NutriTrack.Worker.Domain;

public class DailyLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public DateOnly LogDate { get; set; }

    public User? User { get; set; }
    public List<Meal> Meals { get; set; } = new();
    public List<Workout> Workouts { get; set; } = new();
}
