using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories.IRepository;

namespace NutriTrack.Worker.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db) => _db = db;


    // Retrieves a user by their ID.
    //
    //   SELECT * FROM Users
    //   WHERE id = @userId
    //   LIMIT 1;
    public Task<User?> GetByIdAsync(Guid userId, CancellationToken ct = default)
        => _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);


    // Retrieves a user by their email.
    //
    //   SELECT * FROM Users
    //   WHERE email = @email
    //   LIMIT 1;
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        string normalized = RepositoryHelpers.Normalize(email);
        return _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == normalized, ct);
    }


    // Retrieves a user by their username.
    //
    //   SELECT * FROM Users
    //   WHERE username = @username
    //   LIMIT 1;
    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        string normalized = RepositoryHelpers.Normalize(username);
        return _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == normalized, ct);
    }


    // Checks whether this email is already taken. Returns true or false.
    //
    //   SELECT EXISTS (
    //       SELECT 1 FROM Users WHERE email = @email
    //   );
    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
    {
        string normalized = RepositoryHelpers.Normalize(email);
        return _db.Users.AnyAsync(u => u.Email == normalized, ct);
    }


    // Checks whether this username is already taken. Returns true or false.
    //
    //   SELECT EXISTS (
    //       SELECT 1 FROM Users WHERE username = @username
    //   );
    public Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default)
    {
        string normalized = RepositoryHelpers.Normalize(username);
        return _db.Users.AnyAsync(u => u.Username == normalized, ct);
    }


    // Lists all user IDs, from oldest to most recent.
    //
    //   SELECT id FROM Users
    //   ORDER BY created_at;
    public Task<List<Guid>> ListIdsAsync(CancellationToken ct = default)
        => _db.Users.OrderBy(u => u.CreatedAtUtc).Select(u => u.Id).ToListAsync(ct);


    // Creates a user.
    //
    //   INSERT INTO Users (id, username, email, password_hash, sex, birth_date, created_at, updated_at)
    //   VALUES (@id, @username, @email, @passwordHash, @sex, @birthDate, @createdAt, @updatedAt);
    public Task AddAsync(User user, CancellationToken ct = default)
    {
        user.Username = RepositoryHelpers.Normalize(user.Username);
        user.Email = RepositoryHelpers.Normalize(user.Email);
        return _db.InsertAsync([user], ct);
    }


    // Updates a user. Returns false if they do not exist.
    //
    //   UPDATE Users
    //   SET username = @username,
    //       email = @email,
    //       password_hash = @passwordHash,
    //       sex = @sex,
    //       birth_date = @birthDate,
    //       updated_at = @updatedAt
    //   WHERE id = @id;
    public async Task<bool> UpdateAsync(User user, CancellationToken ct = default)
    {
        user.Username = RepositoryHelpers.Normalize(user.Username);
        user.Email = RepositoryHelpers.Normalize(user.Email);

        return await _db.Users
            .Where(u => u.Id == user.Id)
            .ExecuteUpdateAsync(set => set
                .SetProperty(u => u.Username, user.Username)
                .SetProperty(u => u.Email, user.Email)
                .SetProperty(u => u.PasswordHash, user.PasswordHash)
                .SetProperty(u => u.Sex, user.Sex)
                .SetProperty(u => u.BirthDate, user.BirthDate)
                .SetProperty(u => u.UpdatedAtUtc, user.UpdatedAtUtc), ct) == 1;
    }


    // Deletes a user. ON DELETE CASCADE also removes all their data.
    //
    //   DELETE FROM Users
    //   WHERE id = @userId;
    public async Task<bool> DeleteAsync(Guid userId, CancellationToken ct = default)
        => await _db.Users.Where(u => u.Id == userId).ExecuteDeleteAsync(ct) == 1;
}