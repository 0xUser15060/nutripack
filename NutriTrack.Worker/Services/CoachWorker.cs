using Microsoft.Extensions.Options;
using NutriTrack.Worker.Options;

namespace NutriTrack.Worker.Services;

public sealed class CoachWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly CoachOptions _options;
    private readonly ILogger<CoachWorker> _logger;

    public CoachWorker(IServiceScopeFactory scopes, IOptions<CoachOptions> options, ILogger<CoachWorker> logger)
    {
        _scopes = scopes;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        TimeSpan interval = TimeSpan.FromSeconds(Math.Max(1, _options.IntervalSeconds));
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using AsyncServiceScope scope = _scopes.CreateAsyncScope();
                var coach = scope.ServiceProvider.GetRequiredService<CoachService>();
                await coach.RunOnceAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Coach tick failed.");
            }

            await Task.Delay(interval, stoppingToken);
        }
    }
}
