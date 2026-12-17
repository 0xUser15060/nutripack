using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Utils;

namespace NutriTrack.Worker.Services;

public sealed class CoachService
{
    private readonly UserRepository _users;
    private readonly JournalRepository _journal;
    private readonly ICoachNotifier _notifier;

    public CoachService(UserRepository users, JournalRepository journal, ICoachNotifier notifier)
    {
        _users = users;
        _journal = journal;
        _notifier = notifier;
    }

    public async Task RunOnceAsync(CancellationToken ct = default)
    {
        List<User> users = await _users.GetUsersWithActiveGoalsAsync(ct);
        foreach (User user in users)
        {
            Goal? goal = user.Goals.FirstOrDefault(item => item.IsActive);
            if (goal is null)
                continue;

            DateOnly today = Clock.Today(user.TimeZoneId);
            DailyLog? log = await _journal.GetDailyLogAsync(user.Id, today, ct);
            foreach (CoachNotice notice in CoachRules.Evaluate(goal, log, DateTime.UtcNow))
            {
                if (await _journal.AlertExistsAsync(user.Id, notice.Code, today, ct))
                    continue;

                var alert = new NotificationAlert
                {
                    UserId = user.Id,
                    LogDate = today,
                    Code = notice.Code,
                    Title = notice.Title,
                    Message = notice.Message,
                    Severity = notice.Severity,
                    IsRead = false,
                    CreatedAtUtc = DateTime.UtcNow
                };
                _journal.AddAlert(alert);
                try
                {
                    await _journal.SaveChangesAsync(ct);
                }
                catch (DbUpdateException)
                {
                    continue;
                }

                await _notifier.PublishAsync(user.Id, ToOutput(alert), ct);
            }
        }
    }

    private static NotificationAlertOutput ToOutput(NotificationAlert alert)
        => new(
            alert.Id,
            alert.LogDate,
            alert.Code,
            alert.Title,
            alert.Message,
            alert.Severity,
            alert.IsRead,
            alert.CreatedAtUtc);
}
