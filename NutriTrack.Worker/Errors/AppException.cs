using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Errors;

public sealed class AppException : Exception
{
    public AppException(AppErrorCode code, string message, Exception? innerException = null) : base(message, innerException)
    {
        Code = code;
    }

    public AppErrorCode Code { get; }
}
