using System.Text.Json.Serialization;
using NutriTrack.Shared.Enums;

namespace NutriTrack.Shared.Dtos;

public record RegisterInput(
    string Username,
    string Email,
    string Password,
    [property: JsonRequired] BiologicalSex Sex,
    [property: JsonRequired] DateOnly BirthDate
);

public record LoginInput(
    string Email,
    string Password
);

public record AuthOutput(
    Guid UserId,
    string Username,
    string Email
);
