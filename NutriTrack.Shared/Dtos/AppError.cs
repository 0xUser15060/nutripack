using NutriTrack.Shared.Enums;

namespace NutriTrack.Shared.Dtos;

public record AppError(
    AppErrorCode Code, 
    string Message
);
