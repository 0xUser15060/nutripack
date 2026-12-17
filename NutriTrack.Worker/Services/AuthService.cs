using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Utils;

namespace NutriTrack.Worker.Services;

public sealed class AuthService : IAuthService
{
    private readonly UserRepository _users;
    private readonly PasswordHasher _passwords;

    public AuthService(UserRepository users, PasswordHasher passwords)
    {
        _users = users;
        _passwords = passwords;
    }

    public async Task<AuthOutput?> RegisterAsync(RegisterInput input, CancellationToken ct = default)
    {
        string username = input.Username.Trim();
        string email = input.Email.Trim();

        if (await _users.GetByUsernameAsync(username, ct) is not null
            || await _users.GetByEmailAsync(email, ct) is not null)
            return null;

        var user = new User
        {
            Username = username,
            Email = email,
            DisplayName = username,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
        user.PasswordHash = _passwords.Hash(user, input.Password);

        _users.AddUser(user);
        try
        {
            await _users.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            return null;
        }

        return ToOutput(user);
    }

    public async Task<AuthOutput?> LoginAsync(LoginInput input, CancellationToken ct = default)
    {
        User? user = await _users.GetByEmailAsync(input.Email.Trim(), ct);
        if (user is null || !_passwords.Verify(user, input.Password))
            return null;

        return ToOutput(user);
    }

    private static AuthOutput ToOutput(User user)
        => new(user.Id, user.Username, user.Email);
}
