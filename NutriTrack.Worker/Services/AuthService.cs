using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Dtos;
using NutriTrack.Shared.Enums;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Errors;
using NutriTrack.Worker.Repositories.IRepository;
using NutriTrack.Worker.Services.IServices;
using NutriTrack.Worker.Utils;

namespace NutriTrack.Worker.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly PasswordHasher _passwords;

    public AuthService(IUserRepository users, PasswordHasher passwords)
    {
        _users = users;
        _passwords = passwords;
    }

    public async Task<AuthOutput> RegisterAsync(RegisterInput input, CancellationToken ct = default)
    {
        await EnsureAvailableAsync(input, ct);

        var user = new User
        {
            Username = input.Username,
            Email = input.Email,
            Sex = input.Sex,
            BirthDate = input.BirthDate
        };

        user.PasswordHash = _passwords.Hash(user, input.Password);

        await _users.AddAsync(user, ct); 

        return ToOutput(user);
    }

    public async Task<AuthOutput> LoginAsync(LoginInput input, CancellationToken ct = default)
    {
        User? user = await _users.GetByEmailAsync(input.Email, ct);

        if (user is null || !_passwords.Verify(user, input.Password))
            throw new AppException(AppErrorCode.Validation, "Invalid email or password.");

        return ToOutput(user);
    }

    private async Task EnsureAvailableAsync(RegisterInput input, CancellationToken ct)
    {
        if (await _users.UsernameExistsAsync(input.Username, ct))
            throw new AppException(AppErrorCode.Conflict, "Username is already taken.");

        if (await _users.EmailExistsAsync(input.Email, ct))
            throw new AppException(AppErrorCode.Conflict, "Email is already taken.");
    }

    private static AuthOutput ToOutput(User user)
        => new(user.Id, user.Username, user.Email);
}
