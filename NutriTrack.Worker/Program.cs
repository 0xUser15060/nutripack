using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Validators;
using NutriTrack.Worker.Config;
using NutriTrack.Worker.Hubs;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Options;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Services;
using NutriTrack.Worker.Utils;
using Serilog;

string baseDir = AppContext.BaseDirectory;

string logDirectory = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "NutriTrack",
    "logs");
Directory.CreateDirectory(logDirectory);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        Path.Combine(logDirectory, "nutritrack-.log"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(new WebApplicationOptions
    {
        Args = args,
        ContentRootPath = baseDir
    });

    builder.Host.UseSerilog();

    WorkerOptions workerOpts = builder.Services.AddEnvConfiguration(baseDir);

    builder.Host.UseWindowsService(options => options.ServiceName = workerOpts.ServiceName);
    builder.WebHost.UseUrls(workerOpts.ListenUrl);

    string dbPath = workerOpts.DatabasePath ?? AppDbContext.GetDefaultDatabasePath();
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite($"Data Source={dbPath}"));

    builder.Services.AddScoped<UserRepository>();
    builder.Services.AddScoped<FoodRepository>();
    builder.Services.AddScoped<CatalogRepository>();
    builder.Services.AddScoped<JournalRepository>();
    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<IProfileService, ProfileService>();
    builder.Services.AddScoped<IFoodService, FoodService>();
    builder.Services.AddScoped<IMealService, MealService>();
    builder.Services.AddScoped<IWorkoutService, WorkoutService>();
    builder.Services.AddScoped<IJournalService, JournalService>();
    builder.Services.AddScoped<IAlertService, AlertService>();
    builder.Services.AddScoped<CoachService>();
    builder.Services.AddSingleton<ICoachNotifier, SignalRCoachNotifier>();
    builder.Services.AddHostedService<CoachWorker>();

    builder.Services.AddSingleton<PasswordHasher>();
    builder.Services.AddHttpClient<AiNutritionClient>((sp, client) =>
    {
        var ai = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<AiOptions>>().Value;
        client.Timeout = TimeSpan.FromSeconds(ai.TimeoutSeconds);
    });

    builder.Services.AddControllers()
        .AddJsonOptions(options =>
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.AddValidatorsFromAssemblyContaining<RegisterInputValidator>();
    builder.Services.AddSignalR()
        .AddJsonProtocol(options =>
            options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
    }

    app.MapControllers();
    app.MapHub<CoachHub>("/hubs/coach");

    Log.Information("NutriTrack Worker started on {Url} (DB: {DbPath})", workerOpts.ListenUrl, dbPath);
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "NutriTrack Worker stopped during startup.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
