using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Dtos;
using NutriTrack.Shared.Enums;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Services;
using Xunit;

namespace NutriTrack.Tests;

public sealed class CoachRulesTests
{
    [Fact]
    public void Evaluate_RaisesProteinCeilingAndLateWorkout()
    {
        var started = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc);
        DailyLog log = Day(
            mealAt: started.AddHours(-1),
            kcal: 2500,
            protein: 180,
            workoutStart: started,
            durationMin: 30);
        Goal goal = Target(kcal: 2290, protein: 164);

        List<CoachNotice> notices = CoachRules.Evaluate(goal, log, started.AddMinutes(30 + 45));

        Assert.Contains(notices, notice => notice.Code == AlertCode.ProteinGoalReached);
        Assert.Contains(notices, notice => notice.Code == AlertCode.CalorieCeiling);
        Assert.Contains(notices, notice => notice.Code == AlertCode.PostWorkoutMeal);
    }

    [Fact]
    public void Evaluate_SkipsWorkoutWhenAMealFollowsOrTheGraceIsOpen()
    {
        var started = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc);
        DailyLog followed = Day(started.AddMinutes(10), 100, 10, started, 30);
        DailyLog tooSoon = Day(started.AddHours(-2), 100, 10, started, 30);
        Goal goal = Target(2290, 164);

        Assert.DoesNotContain(
            CoachRules.Evaluate(goal, followed, started.AddHours(2)),
            notice => notice.Code == AlertCode.PostWorkoutMeal);
        Assert.DoesNotContain(
            CoachRules.Evaluate(goal, tooSoon, started.AddMinutes(40)),
            notice => notice.Code == AlertCode.PostWorkoutMeal);
    }

    private static Goal Target(int kcal, double protein)
        => new() { TargetKcal = kcal, TargetProteinGrams = protein };

    private static DailyLog Day(
        DateTime mealAt,
        int kcal,
        double protein,
        DateTime workoutStart,
        int durationMin)
        => new()
        {
            Meals =
            [
                new Meal
                {
                    EatenAtUtc = mealAt,
                    Items =
                    [
                        new MealItem { Kcal = kcal, ProteinGrams = protein }
                    ]
                }
            ],
            Workouts =
            [
                new Workout { StartedAtUtc = workoutStart, DurationMin = durationMin }
            ]
        };
}

public sealed class CoachServiceTests : IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private AppDbContext _db = null!;
    private RecordingNotifier _notifier = null!;
    private CoachService _coach = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _db = new AppDbContext(options);
        await _db.Database.EnsureCreatedAsync();
        _notifier = new RecordingNotifier();
        _coach = new CoachService(new UserRepository(_db), new JournalRepository(_db), _notifier);
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task RunOnce_InsertsEachCodeOnce()
    {
        Guid alexId = Guid.Parse("10000000-0000-0000-0000-000000000001");
        var meals = new MealService(new UserRepository(_db), new FoodRepository(_db), new JournalRepository(_db));
        await meals.AddMealAsync(alexId, new AddMealInput(DateTime.UtcNow, [
            new AddMealItemInput(null, "Test shake", 100, 2500, 200, 10, 5, FoodDataSource.Manual)
        ]));

        await _coach.RunOnceAsync();
        int firstCount = _notifier.Alerts.Count;
        await _coach.RunOnceAsync();

        Assert.Equal(2, firstCount);
        Assert.Equal(firstCount, _notifier.Alerts.Count);
        Assert.Equal(firstCount, await _db.NotificationAlerts.CountAsync(alert => alert.UserId == alexId));
        Assert.Equal(firstCount, await _db.NotificationAlerts.Select(alert => alert.Code).Distinct().CountAsync());
    }

    private sealed class RecordingNotifier : ICoachNotifier
    {
        public List<NotificationAlertOutput> Alerts { get; } = [];

        public Task PublishAsync(Guid userId, NotificationAlertOutput alert, CancellationToken ct = default)
        {
            Alerts.Add(alert);
            return Task.CompletedTask;
        }
    }
}
