using DotNetEnv;
using NutriTrack.Worker.Options;

namespace NutriTrack.Worker.Config;

public static class EnvConfigLoader
{
    public static WorkerOptions AddEnvConfiguration(this IServiceCollection services, string baseDirectory)
    {
        string envPath = Path.Combine(baseDirectory, ".env");
        if (File.Exists(envPath))
        {
            Env.Load(envPath);
        }

        var worker = new WorkerOptions
        {
            ListenUrl = GetString("WORKER_LISTEN_URL", "http://127.0.0.1:5080"),
            DatabasePath = GetNullableString("WORKER_DB_PATH"),
            ServiceName = GetString("WORKER_SERVICE_NAME", "NutriTrackWorker")
        };

        var coach = new CoachOptions
        {
            IntervalSeconds = GetPositiveInt("COACH_INTERVAL_SECONDS", 5)
        };

        var ai = new AiOptions
        {
            Provider = GetString("AI_PROVIDER", "openai"),
            Model = GetString("AI_MODEL", "gpt-4o-mini"),
            BaseUrl = GetString("AI_BASE_URL", "https://api.openai.com/v1"),
            ApiKey = GetString("AI_API_KEY", string.Empty),
            TimeoutSeconds = GetPositiveInt("AI_TIMEOUT_SECONDS", 15)
        };

        services.Configure<WorkerOptions>(opts =>
        {
            opts.ListenUrl = worker.ListenUrl;
            opts.DatabasePath = worker.DatabasePath;
            opts.ServiceName = worker.ServiceName;
        });

        services.Configure<CoachOptions>(opts =>
        {
            opts.IntervalSeconds = coach.IntervalSeconds;
        });

        services.Configure<AiOptions>(opts =>
        {
            opts.Provider = ai.Provider;
            opts.Model = ai.Model;
            opts.BaseUrl = ai.BaseUrl;
            opts.ApiKey = ai.ApiKey;
            opts.TimeoutSeconds = ai.TimeoutSeconds;
        });

        return worker;
    }

    private static string GetString(string key, string fallback)
    {
        string? value = Environment.GetEnvironmentVariable(key);
        return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
    }

    private static string? GetNullableString(string key)
    {
        string? value = Environment.GetEnvironmentVariable(key);
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static int GetPositiveInt(string key, int fallback)
    {
        string? value = Environment.GetEnvironmentVariable(key);
        return int.TryParse(value, out int parsed) && parsed > 0 ? parsed : fallback;
    }
}
