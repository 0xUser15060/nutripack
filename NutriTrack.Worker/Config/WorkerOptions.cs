namespace NutriTrack.Worker.Config;

public sealed class WorkerOptions
{
    public required string ListenUrl { get; set; } 
    public required string? DatabasePath { get; set; }
    public required string ServiceName { get; set; } 
}
