namespace NutriTrack.Worker.Options;

public sealed class AiOptions
{
    public required string Provider { get; set; }
    public required string Model { get; set; }
    public required string BaseUrl { get; set; } 
    public required string ApiKey { get; set; }
    public required int TimeoutSeconds { get; set; }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);
}
