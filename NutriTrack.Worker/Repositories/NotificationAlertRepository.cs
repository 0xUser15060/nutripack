using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories.IRepository;

namespace NutriTrack.Worker.Repositories;

public sealed class NotificationAlertRepository : INotificationAlertRepository
{
    private readonly AppDbContext _db;

    public NotificationAlertRepository(AppDbContext db) => _db = db;


    // Creates an alert, unless the same one already exists for that day.
    //
    //   INSERT INTO NotificationAlerts (id, user_id, log_date, code, title,
    //                                   message, severity, is_read, created_at)
    //   VALUES (@id, @userId, @logDate, @code, @title,
    //           @message, @severity, 0, @createdAt)
    //   ON CONFLICT (user_id, code, log_date) DO NOTHING;  
    //
    // Returns true if the alert was inserted.
    public async Task<bool> TryAddAsync(NotificationAlert alert, CancellationToken ct = default)
    {
        int inserted = await _db.Database.ExecuteSqlAsync($"""
            INSERT INTO NotificationAlerts (
                id, user_id, log_date, code, title, message, severity, is_read, created_at
            ) VALUES (
                {alert.Id}, {alert.UserId}, {alert.LogDate}, {RepositoryHelpers.ToSql(alert.Code)}, {alert.Title},
                {alert.Message}, {RepositoryHelpers.ToSql(alert.Severity)}, 0, {RepositoryHelpers.ToSql(alert.CreatedAtUtc)}
            )
            ON CONFLICT (user_id, code, log_date) DO NOTHING
            """, ct);
        return inserted == 1;
    }


    // Unread alerts, from most recent to oldest.
    //
    //   SELECT * FROM NotificationAlerts
    //   WHERE user_id = @userId
    //     AND is_read = 0
    //   ORDER BY created_at DESC;
    public Task<List<NotificationAlert>> GetUnreadAsync(Guid userId, CancellationToken ct = default)
        => _db.NotificationAlerts
            .AsNoTracking()
            .Where(a => a.UserId == userId && !a.IsRead)
            .OrderByDescending(a => a.CreatedAtUtc)
            .ToListAsync(ct);


    // Marks an alert as read.
    //
    //   UPDATE NotificationAlerts
    //   SET is_read = 1
    //   WHERE id = @alertId
    //     AND user_id = @userId;
    public async Task<bool> MarkAsReadAsync(Guid userId, Guid alertId, CancellationToken ct = default)
        => await _db.NotificationAlerts
            .Where(a => a.Id == alertId && a.UserId == userId)
            .ExecuteUpdateAsync(set => set.SetProperty(a => a.IsRead, true), ct) == 1;
}