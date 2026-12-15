namespace NutriTrack.Shared.Dtos;

public record RegisterInput(
    string Username,
    string Email,
    string Password
);

public record LoginInput(
    string Email,
    string Password
);

public record AuthOutput(
    Guid UserID,
    string Username,
    string Email
);
