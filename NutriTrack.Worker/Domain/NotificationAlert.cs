using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Domain;

public class NotificationAlert
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public DateOnly LogDate { get; set; }
    public CodeCoach Code { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public SeverityAlert Severity { get; set; } = SeverityAlert.Info;
    public bool IsRead { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
