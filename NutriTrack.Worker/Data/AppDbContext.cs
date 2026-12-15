using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public AppDbContext()
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<BodyMeasurement> BodyMeasurements => Set<BodyMeasurement>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<DailyLog> DailyLogs => Set<DailyLog>();
    public DbSet<Meal> Meals => Set<Meal>();
    public DbSet<MealItem> MealItems => Set<MealItem>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<FoodReference> FoodReferences => Set<FoodReference>();
    public DbSet<FoodAlias> FoodAliases => Set<FoodAlias>();
    public DbSet<ActivityCatalog> ActivityCatalogs => Set<ActivityCatalog>();
    public DbSet<NotificationAlert> NotificationAlerts => Set<NotificationAlert>();

    public static string GetDefaultDatabasePath()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string folder = Path.Combine(localAppData, "NutriTrack");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, "nutritrack.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source={GetDefaultDatabasePath()}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Sex).HasConversion<string>();
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Goal>(entity =>
        {
            entity.Property(g => g.SexSnapshot).HasConversion<string>();
            entity.Property(g => g.ActivityLevel).HasConversion<string>();
            entity.Property(g => g.GoalType).HasConversion<string>();
        });

        modelBuilder.Entity<Meal>()
            .Property(m => m.Source)
            .HasConversion<string>();

        modelBuilder.Entity<FoodReference>()
            .HasIndex(f => f.CanonicalName)
            .IsUnique();

        modelBuilder.Entity<FoodAlias>(entity =>
        {
            entity.HasIndex(a => a.AliasNormalized).IsUnique();
            entity.HasOne(a => a.FoodReference)
                  .WithMany(f => f.Aliases)
                  .HasForeignKey(a => a.FoodReferenceId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DailyLog>(entity =>
        {
            entity.HasIndex(d => new { d.UserId, d.LogDate }).IsUnique();
        });

        modelBuilder.Entity<MealItem>(entity =>
        {
            entity.HasOne(i => i.Meal)
                  .WithMany(m => m.Items)
                  .HasForeignKey(i => i.MealId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.FoodReference)
                  .WithMany()
                  .HasForeignKey(i => i.FoodReferenceId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ActivityCatalog>()
            .HasIndex(a => a.Code)
            .IsUnique();

        modelBuilder.Entity<NotificationAlert>(entity =>
        {
            entity.Property(n => n.Code).HasConversion<string>();
            entity.Property(n => n.Severity).HasConversion<string>();

            entity.HasIndex(n => new { n.UserId, n.Code, n.LogDate }).IsUnique();
        });

        SeedData.Apply(modelBuilder);
    }
}
