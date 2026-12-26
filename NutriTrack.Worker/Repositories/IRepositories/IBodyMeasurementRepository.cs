using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories.IRepository;

public interface IBodyMeasurementRepository
{
    Task<decimal?> GetLatestWeightAsync(Guid userId, DateTime endUtc, CancellationToken ct = default);
    Task<decimal?> GetLatestHeightAsync(Guid userId, DateTime endUtc, CancellationToken ct = default);
    Task<decimal?> GetLatestWeightInRangeAsync(Guid userId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default);
    Task<List<BodyMeasurement>> GetHistoryAsync(Guid userId, CancellationToken ct = default);
    Task<BodyMeasurement?> GetByIdAsync(Guid userId, Guid measurementId, CancellationToken ct = default);
    Task AddAsync(BodyMeasurement measurement, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid userId, Guid measurementId, CancellationToken ct = default);
}
