using Microsoft.AspNetCore.SignalR;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Hubs;

namespace NutriTrack.Worker.Services;

public sealed class SignalRCoachNotifier : ICoachNotifier
{
    private readonly IHubContext<CoachHub> _hub;

    public SignalRCoachNotifier(IHubContext<CoachHub> hub) => _hub = hub;

    public Task PublishAsync(Guid userId, NotificationAlertOutput alert, CancellationToken ct = default)
        => _hub.Clients.Group(userId.ToString()).SendAsync("ReceiveAlert", alert, ct);
}
