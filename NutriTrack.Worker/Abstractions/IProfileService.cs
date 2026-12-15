using NutriTrack.Shared.Dtos;

namespace NutriTrack.Worker.Abstractions;

public interface IProfileService
{
    Task<ProfileOutput?> GetProfileAsync(Guid userId, CancellationToken ct = default);
    Task<ProfileOutput> UpdateProfileAsync(Guid userId, UpdateProfileInput input, CancellationToken ct = default);
}
