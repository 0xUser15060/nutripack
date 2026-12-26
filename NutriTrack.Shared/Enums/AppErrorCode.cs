using System.Text.Json.Serialization;

namespace NutriTrack.Shared.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<AppErrorCode>))]
public enum AppErrorCode
{
    Validation,
    NotFound,
    Conflict,
    Unavailable,
    Unexpected
}
