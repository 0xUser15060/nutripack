using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Services;
using Xunit;

namespace NutriTrack.Tests;

public sealed class WorkoutAndJournalTests : IAsyncLifetime
{
    private static readonly Guid AlexId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid ChickenId = Guid.Parse("50000000-0000-0000-0000-000000000001");

    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private AppDbContext _db = null!;
    private WorkoutService _workouts = null!;
    private JournalService _journal = null!;
    private MealService _meals = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _db = new AppDbContext(options);
        await _db.Database.EnsureCreatedAsync();

        var users = new UserRepository(_db);
        var journal = new JournalRepository(_db);
        _workouts = new WorkoutService(users, new CatalogRepository(_db), journal);
        _journal = new JournalService(users, journal);
        _meals = new MealService(users, new FoodRepository(_db), journal);
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task Catalog_ContainsRunning()
    {
        List<ActivityCatalogOutput> activities = await _workouts.GetActivityCatalogAsync();

        ActivityCatalogOutput running = Assert.Single(activities, activity => activity.Code == "run_moderate");
        Assert.Equal("Running", running.Label);
        Assert.Equal(8, running.Met);
    }

    [Fact]
    public async Task AddWorkout_UsesLatestWeightMetAndParisDay()
    {
        var startedAt = new DateTime(2026, 1, 15, 23, 30, 0, DateTimeKind.Utc);

        WorkoutOutput workout = await _workouts.AddWorkoutAsync(
            AlexId,
            new AddWorkoutInput("run_moderate", "Easy run", startedAt, 30));

        Assert.Equal("run_moderate", workout.ActivityCode);
        Assert.Equal("Easy run", workout.Label);
        Assert.Equal(8, workout.Met);
        Assert.Equal(82, workout.WeightKgUsed);
        Assert.Equal(328, workout.KcalBurned);

        DateOnly logDate = await _db.DailyLogs
            .Where(log => log.UserId == AlexId)
            .Select(log => log.LogDate)
            .SingleAsync();
        Assert.Equal(new DateOnly(2026, 1, 16), logDate);
    }

    [Fact]
    public async Task AddWorkout_ThrowsWhenCodeOrWeightIsMissing()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _workouts.AddWorkoutAsync(AlexId, new AddWorkoutInput("nope", null, null, 20)));

        var user = new User { Username = "sam", Email = "sam@nutritrack.local", PasswordHash = "x" };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _workouts.AddWorkoutAsync(user.Id, new AddWorkoutInput("run_moderate", null, null, 20)));
    }

    [Fact]
    public async Task DeleteWorkout_RemovesOnlyTheOwnersSession()
    {
        WorkoutOutput workout = await _workouts.AddWorkoutAsync(
            AlexId,
            new AddWorkoutInput("run_moderate", null, null, 30));

        Assert.False(await _workouts.DeleteWorkoutAsync(Guid.NewGuid(), workout.ID));
        Assert.True(await _workouts.DeleteWorkoutAsync(AlexId, workout.ID));
        Assert.False(await _db.Workouts.AnyAsync(row => row.Id == workout.ID));
    }

    [Fact]
    public async Task Summary_SubtractsFoodFromTarget_AndKeepsExerciseSeparate()
    {
        var at = new DateTime(2026, 1, 15, 23, 30, 0, DateTimeKind.Utc);
        await _meals.AddMealAsync(AlexId, new AddMealInput(at, [
            new AddMealItemInput(ChickenId, null, 100, null, null, null, null, NutriTrack.Shared.Enums.FoodDataSource.Local)
        ]));
        await _workouts.AddWorkoutAsync(AlexId, new AddWorkoutInput("run_moderate", null, at, 30));

        DailySummaryOutput? day = await _journal.GetDailySummaryAsync(AlexId, new DateOnly(2026, 1, 16));

        Assert.NotNull(day);
        Assert.Equal(165, day.KcalIn);
        Assert.Equal(328, day.KcalOut);
        Assert.Equal(2290 - 165, day.KcalRemaining);
        Assert.Equal(165 - 328, day.KcalNet);
        Assert.Equal(31.0, day.TotalProteinGrams);
        Assert.Single(day.Meals);
        Assert.Single(day.Workouts);
        Assert.Empty(day.UnreadAlerts);
    }

    [Fact]
    public async Task Summary_UsesZeroTargetWhenThereIsNoActiveGoal()
    {
        var user = new User { Username = "sam", Email = "sam@nutritrack.local", PasswordHash = "x" };
        _db.Users.Add(user);
        _db.BodyMeasurements.Add(new BodyMeasurement { UserId = user.Id, WeightKg = 70 });
        await _db.SaveChangesAsync();

        var at = new DateTime(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc);
        await _meals.AddMealAsync(user.Id, new AddMealInput(at, [
            new AddMealItemInput(ChickenId, null, 100, null, null, null, null, NutriTrack.Shared.Enums.FoodDataSource.Local)
        ]));

        DailySummaryOutput? day = await _journal.GetDailySummaryAsync(user.Id, new DateOnly(2026, 1, 15));

        Assert.NotNull(day);
        Assert.Equal(165, day.KcalIn);
        Assert.Equal(0, day.KcalOut);
        Assert.Equal(-165, day.KcalRemaining);
        Assert.Single(day.Meals);
        Assert.Null(await _journal.GetDailySummaryAsync(Guid.NewGuid(), null));
    }
}
