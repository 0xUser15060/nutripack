using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Domain;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public required BiologicalSex Sex { get; set; }
    public required DateOnly BirthDate { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public int GetAgeOn(DateOnly referenceDate)
    {
        int age = referenceDate.Year - BirthDate.Year;
        if (BirthDate > referenceDate.AddYears(-age))
            age--;
        return Math.Max(0, age);
    }
}
