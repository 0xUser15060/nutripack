using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories;

public sealed class UserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db) => _db = db;

    public Task<User?> GetByIdAsync(Guid userId, CancellationToken ct = default)
        => _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
        => _db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);

    public Task<BodyMeasurement?> GetLatestMeasurementAsync(Guid userId, CancellationToken ct = default)
        => _db.BodyMeasurements
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.MeasuredAtUtc)
            .FirstOrDefaultAsync(ct);

    public Task<List<BodyMeasurement>> GetMeasurementsAsync(Guid userId, CancellationToken ct = default)
        => _db.BodyMeasurements
            .Where(m => m.UserId == userId)
            .OrderBy(m => m.MeasuredAtUtc)
            .ToListAsync(ct);

    public Task<Goal?> GetActiveGoalAsync(Guid userId, CancellationToken ct = default)
        => _db.Goals
            .Where(g => g.UserId == userId && g.IsActive)
            .FirstOrDefaultAsync(ct);

    public Task<List<Goal>> GetActiveGoalsListAsync(Guid userId, CancellationToken ct = default)
        => _db.Goals
            .Where(g => g.UserId == userId && g.IsActive)
            .ToListAsync(ct);

    public Task<List<User>> GetUsersWithActiveGoalsAsync(CancellationToken ct = default)
        => _db.Users
            .Where(u => u.Goals.Any(g => g.IsActive))
            .Include(u => u.Goals.Where(g => g.IsActive))
            .ToListAsync(ct);

    public void AddUser(User user) => _db.Users.Add(user);
    public void AddMeasurement(BodyMeasurement measurement) => _db.BodyMeasurements.Add(measurement);
    public void AddGoal(Goal goal) => _db.Goals.Add(goal);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
