namespace NutriTrack.Shared.Dtos;

public static class AppErrorCode
{
    public const string Validation = "Validation";
    public const string NotFound = "NotFound";
    public const string Conflict = "Conflict";
    public const string AiUnavailable = "AiUnavailable";
}

public record AppError(string Code, string Message);
