using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Domain;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public BiologicalSex Sex { get; set; } = BiologicalSex.Male;
    public DateOnly BirthDate { get; set; }
    public double HeightCm { get; set; }
    public string TimeZoneId { get; set; } = "Europe/Paris";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<BodyMeasurement> BodyMeasurements { get; set; } = new();
    public List<Goal> Goals { get; set; } = new();
    public List<DailyLog> DailyLogs { get; set; } = new();
    public List<NotificationAlert> Alerts { get; set; } = new();

    public int GetAgeOn(DateOnly referenceDate)
    {
        int age = referenceDate.Year - BirthDate.Year;
        if (BirthDate > referenceDate.AddYears(-age))
            age--;
        return Math.Max(0, age);
    }
}
