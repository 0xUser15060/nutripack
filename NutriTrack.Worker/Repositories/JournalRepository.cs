using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Enums;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Repositories;

public sealed class JournalRepository
{
    private readonly AppDbContext _db;

    public JournalRepository(AppDbContext db) => _db = db;

    public Task<DailyLog?> GetDailyLogAsync(Guid userId, DateOnly logDate, CancellationToken ct = default)
        => _db.DailyLogs
            .Include(d => d.Meals).ThenInclude(m => m.Items)
            .Include(d => d.Workouts)
            .FirstOrDefaultAsync(d => d.UserId == userId && d.LogDate == logDate, ct);

    public Task<Meal?> GetMealForUserAsync(Guid userId, Guid mealId, CancellationToken ct = default)
        => _db.Meals
            .Include(m => m.DailyLog)
            .FirstOrDefaultAsync(m => m.Id == mealId && m.DailyLog!.UserId == userId, ct);

    public Task<MealItem?> GetMealItemForUserAsync(Guid userId, Guid itemId, CancellationToken ct = default)
        => _db.MealItems
            .Include(i => i.FoodReference)
            .Include(i => i.Meal).ThenInclude(m => m!.DailyLog)
            .FirstOrDefaultAsync(i => i.Id == itemId && i.Meal!.DailyLog!.UserId == userId, ct);

    public Task<Workout?> GetWorkoutForUserAsync(Guid userId, Guid workoutId, CancellationToken ct = default)
        => _db.Workouts
            .Include(w => w.DailyLog)
            .FirstOrDefaultAsync(w => w.Id == workoutId && w.DailyLog!.UserId == userId, ct);

    public Task<List<NotificationAlert>> GetUnreadAlertsAsync(Guid userId, DateOnly logDate, CancellationToken ct = default)
        => _db.NotificationAlerts
            .AsNoTracking()
            .Where(a => a.UserId == userId && a.LogDate == logDate && !a.IsRead)
            .OrderByDescending(a => a.CreatedAtUtc)
            .ToListAsync(ct);

    public Task<NotificationAlert?> GetAlertForUserAsync(Guid userId, Guid alertId, CancellationToken ct = default)
        => _db.NotificationAlerts
            .FirstOrDefaultAsync(a => a.Id == alertId && a.UserId == userId, ct);

    public Task<bool> AlertExistsAsync(Guid userId, AlertCode code, DateOnly logDate, CancellationToken ct = default)
        => _db.NotificationAlerts
            .AnyAsync(a => a.UserId == userId && a.Code == code && a.LogDate == logDate, ct);

    public void AddDailyLog(DailyLog log) => _db.DailyLogs.Add(log);
    public Task<int> CountOtherItemsAsync(Guid mealId, Guid itemId, CancellationToken ct = default)
        => _db.MealItems.CountAsync(i => i.MealId == mealId && i.Id != itemId, ct);

    public void AddMeal(Meal meal) => _db.Meals.Add(meal);
    public void RemoveMeal(Meal meal) => _db.Meals.Remove(meal);
    public void RemoveMealItem(MealItem item) => _db.MealItems.Remove(item);
    public void AddWorkout(Workout workout) => _db.Workouts.Add(workout);
    public void RemoveWorkout(Workout workout) => _db.Workouts.Remove(workout);
    public void AddAlert(NotificationAlert alert) => _db.NotificationAlerts.Add(alert);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
