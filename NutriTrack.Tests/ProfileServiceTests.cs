using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Dtos;
using NutriTrack.Shared.Enums;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Services;
using NutriTrack.Worker.Utils;
using Xunit;

namespace NutriTrack.Tests;

public sealed class ProfileServiceTests : IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private AppDbContext _db = null!;
    private ProfileService _profile = null!;
    private User _user = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _db = new AppDbContext(options);
        await _db.Database.EnsureCreatedAsync();
        _user = new User
        {
            Username = "sam",
            Email = "sam@nutritrack.local",
            PasswordHash = "x",
            DisplayName = "sam"
        };
        _db.Users.Add(_user);
        await _db.SaveChangesAsync();
        _profile = new ProfileService(new UserRepository(_db));
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task Get_ReturnsNullUntilAnActiveGoalExists()
    {
        Assert.Null(await _profile.GetProfileAsync(_user.Id));
    }

    [Fact]
    public async Task Get_ThrowsWhenUserIsMissing()
    {
        KeyNotFoundException error = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _profile.GetProfileAsync(Guid.NewGuid()));

        Assert.Equal("User not found.", error.Message);
    }

    [Fact]
    public async Task Update_StoresMeasurementGoalAndReplacesTheActiveOne()
    {
        DateOnly birth = Clock.Today("Europe/Paris").AddYears(-20);
        UpdateProfileInput first = Sample(birth, weightKg: 82, targetKg: 76);
        UpdateProfileInput second = Sample(birth, weightKg: 80, targetKg: 75);

        ProfileOutput created = await _profile.UpdateProfileAsync(_user.Id, first);
        ProfileOutput updated = await _profile.UpdateProfileAsync(_user.Id, second);
        ProfileOutput? loaded = await _profile.GetProfileAsync(_user.Id);

        Assert.Equal(1800, created.ActiveGoal.Bmr);
        Assert.Equal(2790, created.ActiveGoal.Tdee);
        Assert.Equal(2290, created.ActiveGoal.TargetKcal);
        Assert.Equal(164.0, created.ActiveGoal.TargetProteinGrams);
        Assert.Equal(65.6, created.ActiveGoal.TargetFatsGrams);
        Assert.Equal(260.9, created.ActiveGoal.TargetCarbsGrams);
        Assert.Equal(76, created.ActiveGoal.TargetWeightKg);
        Assert.Equal(20, created.User.CurrentAge);

        Assert.Equal(80, updated.User.CurrentWeightKg);
        Assert.Equal(75, updated.ActiveGoal.TargetWeightKg);
        Assert.Equal(new[] { 82.0, 80.0 }, updated.Weights.Select(point => point.WeightKg).ToArray());
        Assert.Equal(1, await _db.Goals.CountAsync(goal => goal.UserId == _user.Id && goal.IsActive));
        Assert.Equal(1, await _db.Goals.CountAsync(goal => goal.UserId == _user.Id && !goal.IsActive));
        Assert.NotNull(loaded);
        Assert.Equal(updated.ActiveGoal.ID, loaded.ActiveGoal.ID);
    }

    [Fact]
    public async Task Update_ThrowsWhenUserIsMissing()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _profile.UpdateProfileAsync(Guid.NewGuid(), Sample(new DateOnly(2000, 1, 1), 82, 76)));
    }

    private static UpdateProfileInput Sample(DateOnly birth, double weightKg, double targetKg)
        => new(
            "Sam",
            BiologicalSex.Male,
            birth,
            weightKg,
            172,
            ActivityLevel.Moderate,
            GoalType.Lose,
            targetKg);
}
