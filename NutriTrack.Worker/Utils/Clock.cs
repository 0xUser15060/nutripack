namespace NutriTrack.Worker.Utils;

public static class Clock
{
    public const string DefaultTimeZoneId = "Europe/Paris";

    public static DateTime UtcNow() => DateTime.UtcNow;

    public static DateOnly Today(string? timeZoneId = null)
    {
        return ToLocalDate(DateTime.UtcNow, timeZoneId);
    }

    public static DateOnly ToLocalDate(DateTime utcDateTime, string? timeZoneId = null)
    {
        DateTime utc = utcDateTime.Kind == DateTimeKind.Utc
            ? utcDateTime
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);

        string zoneId = string.IsNullOrWhiteSpace(timeZoneId) ? DefaultTimeZoneId : timeZoneId;
        TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
        DateTime local = TimeZoneInfo.ConvertTimeFromUtc(utc, zone);
        return DateOnly.FromDateTime(local);
    }
}
