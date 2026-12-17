using Microsoft.AspNetCore.SignalR;

namespace NutriTrack.Worker.Hubs;

public sealed class CoachHub : Hub
{
    public Task Join(Guid userId)
        => Groups.AddToGroupAsync(Context.ConnectionId, userId.ToString());
}
