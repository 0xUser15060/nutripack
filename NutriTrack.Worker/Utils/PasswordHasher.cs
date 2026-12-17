using Microsoft.AspNetCore.Identity;
using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Utils;

public sealed class PasswordHasher
{
    private readonly PasswordHasher<User> _inner = new();

    public string Hash(User user, string plainPassword)
    {
        return _inner.HashPassword(user, plainPassword);
    }

    public bool Verify(User user, string plainPassword)
    {
        if (string.IsNullOrWhiteSpace(user.PasswordHash))
            return false;

        PasswordVerificationResult result = _inner.VerifyHashedPassword(user, user.PasswordHash, plainPassword);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
