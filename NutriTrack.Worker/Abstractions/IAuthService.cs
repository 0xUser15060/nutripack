using NutriTrack.Shared.Dtos;

namespace NutriTrack.Worker.Abstractions;

public interface IAuthService
{
    Task<AuthOutput?> RegisterAsync(RegisterInput input, CancellationToken ct = default);
    Task<AuthOutput?> LoginAsync(LoginInput input, CancellationToken ct = default);
}
