using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Services;
using NutriTrack.Worker.Utils;
using Xunit;

namespace NutriTrack.Tests;

public sealed class AuthServiceTests : IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private AppDbContext _db = null!;
    private AuthService _auth = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _db = new AppDbContext(options);
        await _db.Database.EnsureCreatedAsync();
        _auth = new AuthService(new UserRepository(_db), new PasswordHasher());
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task Register_CreatesUserWithoutGoal_AndLoginChecksPassword()
    {
        AuthOutput? created = await _auth.RegisterAsync(new RegisterInput("sam", "sam@nutritrack.local", "Sam12345!"));

        Assert.NotNull(created);
        Assert.Equal("sam", created.Username);
        Assert.Equal("sam@nutritrack.local", created.Email);
        Assert.Empty(await _db.Goals.Where(goal => goal.UserId == created.UserID).ToListAsync());
        Assert.Empty(await _db.BodyMeasurements.Where(measurement => measurement.UserId == created.UserID).ToListAsync());

        Assert.NotNull(await _auth.LoginAsync(new LoginInput("sam@nutritrack.local", "Sam12345!")));
        Assert.Null(await _auth.LoginAsync(new LoginInput("sam@nutritrack.local", "WrongPassword")));
        Assert.Null(await _auth.LoginAsync(new LoginInput("missing@nutritrack.local", "Sam12345!")));
    }

    [Fact]
    public async Task Register_ReturnsNullWhenUsernameOrEmailIsTaken()
    {
        await _auth.RegisterAsync(new RegisterInput("sam", "sam@nutritrack.local", "Sam12345!"));

        Assert.Null(await _auth.RegisterAsync(new RegisterInput("sam", "other@nutritrack.local", "Sam12345!")));
        Assert.Null(await _auth.RegisterAsync(new RegisterInput("other", "sam@nutritrack.local", "Sam12345!")));
        Assert.Null(await _auth.RegisterAsync(new RegisterInput("Alex", "alex@nutritrack.local", "Sam12345!")));
    }
}
