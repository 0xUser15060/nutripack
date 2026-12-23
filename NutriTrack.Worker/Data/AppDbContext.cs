using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Enums;
using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}

    public AppDbContext()
    {}

    public DbSet<User> Users => Set<User>();
    public DbSet<BodyMeasurement> BodyMeasurements => Set<BodyMeasurement>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<Meal> Meals => Set<Meal>();
    public DbSet<MealItem> MealItems => Set<MealItem>();
    public DbSet<FoodReference> FoodReferences => Set<FoodReference>();
    public DbSet<ActivityCatalog> ActivityCatalogs => Set<ActivityCatalog>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<NotificationAlert> NotificationAlerts => Set<NotificationAlert>();
    public DbSet<DailySummary> DailySummaries => Set<DailySummary>();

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

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Also applies to decimal? properties.
        configurationBuilder.Properties<decimal>().HaveConversion<DecimalToRealConverter>();
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();

        configurationBuilder.Properties<BiologicalSex>().HaveConversion<SnakeCaseEnumConverter<BiologicalSex>>();
        configurationBuilder.Properties<ActivityLevel>().HaveConversion<SnakeCaseEnumConverter<ActivityLevel>>();
        configurationBuilder.Properties<GoalType>().HaveConversion<SnakeCaseEnumConverter<GoalType>>();
        configurationBuilder.Properties<SourceData>().HaveConversion<SnakeCaseEnumConverter<SourceData>>();
        configurationBuilder.Properties<CodeCoach>().HaveConversion<SnakeCaseEnumConverter<CodeCoach>>();
        configurationBuilder.Properties<SeverityAlert>().HaveConversion<SnakeCaseEnumConverter<SeverityAlert>>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Username).HasColumnName("username");
            entity.Property(x => x.Email).HasColumnName("email");
            entity.Property(x => x.PasswordHash).HasColumnName("password_hash");
            entity.Property(x => x.Sex).HasColumnName("sex");
            entity.Property(x => x.BirthDate).HasColumnName("birth_date");
            entity.Property(x => x.CreatedAtUtc).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at");

            entity.HasIndex(x => x.Email, "UX_Users_Email").IsUnique();
            entity.HasIndex(x => x.Username, "UX_Users_Username").IsUnique();
        });

        modelBuilder.Entity<BodyMeasurement>(entity =>
        {
            entity.ToTable("BodyMeasurements", table =>
            {
                table.HasCheckConstraint("CK_BodyMeasurements_weight_kg", "weight_kg > 0");
                table.HasCheckConstraint("CK_BodyMeasurements_height_cm", "height_cm IS NULL OR height_cm > 0");
            });

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.WeightKg).HasColumnName("weight_kg");
            entity.Property(x => x.HeightCm).HasColumnName("height_cm");
            entity.Property(x => x.MeasuredAtUtc).HasColumnName("measured_at");

            entity.HasOne<User>().WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => new { x.UserId, x.MeasuredAtUtc }, "IX_BodyMeasurements_UserMeasuredAt");
        });

        modelBuilder.Entity<Goal>(entity =>
        {
            entity.ToTable("Goals", table =>
            {
                table.HasCheckConstraint("CK_Goals_target_weight_kg", "target_weight_kg > 0");
                table.HasCheckConstraint("CK_Goals_target_kcal", "target_kcal > 0");
                table.HasCheckConstraint("CK_Goals_target_protein_g", "target_protein_g >= 0");
                table.HasCheckConstraint("CK_Goals_target_carbs_g", "target_carbs_g >= 0");
                table.HasCheckConstraint("CK_Goals_target_fats_g", "target_fats_g >= 0");
            });

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.BodyMeasurementId).HasColumnName("body_measurement_id");
            entity.Property(x => x.ActivityLevel).HasColumnName("activity");
            entity.Property(x => x.GoalType).HasColumnName("goal");
            entity.Property(x => x.TargetWeightKg).HasColumnName("target_weight_kg");
            entity.Property(x => x.TargetKcal).HasColumnName("target_kcal");
            entity.Property(x => x.TargetProteinGrams).HasColumnName("target_protein_g");
            entity.Property(x => x.TargetCarbsGrams).HasColumnName("target_carbs_g");
            entity.Property(x => x.TargetFatsGrams).HasColumnName("target_fats_g");
            entity.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(x => x.CreatedAtUtc).HasColumnName("created_at");

            entity.HasOne<User>().WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<BodyMeasurement>().WithMany()
                .HasForeignKey(x => x.BodyMeasurementId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.UserId, "UX_Goals_OneActivePerUser").IsUnique().HasFilter("is_active = 1");
        });

        modelBuilder.Entity<Meal>(entity =>
        {
            entity.ToTable("Meals");

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.EatenAtUtc).HasColumnName("eaten_at");

            entity.HasOne<User>().WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => new { x.UserId, x.EatenAtUtc }, "IX_Meals_UserEatenAt");
        });

        modelBuilder.Entity<MealItem>(entity =>
        {
            entity.ToTable("MealItems", table =>
            {
                table.HasCheckConstraint("CK_MealItems_grams", "grams > 0");
                table.HasCheckConstraint("CK_MealItems_kcal", "kcal >= 0");
                table.HasCheckConstraint("CK_MealItems_protein_g", "protein_g >= 0");
                table.HasCheckConstraint("CK_MealItems_carbs_g", "carbs_g >= 0");
                table.HasCheckConstraint("CK_MealItems_fats_g", "fats_g >= 0");
            });

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.MealId).HasColumnName("meal_id");
            entity.Property(x => x.FoodReferenceId).HasColumnName("food_reference_id");
            entity.Property(x => x.DisplayName).HasColumnName("display_name");
            entity.Property(x => x.Grams).HasColumnName("grams");
            entity.Property(x => x.Kcal).HasColumnName("kcal");
            entity.Property(x => x.ProteinGrams).HasColumnName("protein_g");
            entity.Property(x => x.CarbsGrams).HasColumnName("carbs_g");
            entity.Property(x => x.FatsGrams).HasColumnName("fats_g");
            entity.Property(x => x.Source).HasColumnName("source");

            entity.HasOne<Meal>().WithMany()
                .HasForeignKey(x => x.MealId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<FoodReference>().WithMany()
                .HasForeignKey(x => x.FoodReferenceId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<FoodReference>(entity =>
        {
            entity.ToTable("FoodReferences", table =>
            {
                table.HasCheckConstraint("CK_FoodReferences_kcal_per_100g", "kcal_per_100g >= 0");
                table.HasCheckConstraint("CK_FoodReferences_protein_per_100g", "protein_per_100g >= 0");
                table.HasCheckConstraint("CK_FoodReferences_carbs_per_100g", "carbs_per_100g >= 0");
                table.HasCheckConstraint("CK_FoodReferences_fats_per_100g", "fats_per_100g >= 0");
            });

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.CanonicalName).HasColumnName("canonical_name");
            entity.Property(x => x.KcalPer100g).HasColumnName("kcal_per_100g");
            entity.Property(x => x.ProteinPer100g).HasColumnName("protein_per_100g");
            entity.Property(x => x.CarbsPer100g).HasColumnName("carbs_per_100g");
            entity.Property(x => x.FatsPer100g).HasColumnName("fats_per_100g");

            entity.HasIndex(x => x.CanonicalName, "UX_FoodReferences_CanonicalName").IsUnique();
        });

        modelBuilder.Entity<ActivityCatalog>(entity =>
        {
            entity.ToTable("ActivityCatalogs", table =>
            {
                table.HasCheckConstraint("CK_ActivityCatalogs_met", "met > 0");
            });

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Code).HasColumnName("code");
            entity.Property(x => x.Label).HasColumnName("label");
            entity.Property(x => x.Met).HasColumnName("met");

            entity.HasIndex(x => x.Code, "UX_ActivityCatalogs_Code").IsUnique();
        });

        modelBuilder.Entity<Workout>(entity =>
        {
            entity.ToTable("Workouts", table =>
            {
                table.HasCheckConstraint("CK_Workouts_duration_min", "duration_min > 0");
                table.HasCheckConstraint("CK_Workouts_met", "met > 0");
                table.HasCheckConstraint("CK_Workouts_weight_kg_used", "weight_kg_used > 0");
                table.HasCheckConstraint("CK_Workouts_kcal_burned", "kcal_burned >= 0");
            });

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.ActivityId).HasColumnName("activity_id");
            entity.Property(x => x.Label).HasColumnName("label");
            entity.Property(x => x.StartedAtUtc).HasColumnName("started_at");
            entity.Property(x => x.DurationMin).HasColumnName("duration_min");
            entity.Property(x => x.Met).HasColumnName("met");
            entity.Property(x => x.WeightKgUsed).HasColumnName("weight_kg_used");
            entity.Property(x => x.KcalBurned).HasColumnName("kcal_burned");

            entity.HasOne<User>().WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<ActivityCatalog>().WithMany()
                .HasForeignKey(x => x.ActivityId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(x => new { x.UserId, x.StartedAtUtc }, "IX_Workouts_UserStartedAt");
        });

        modelBuilder.Entity<NotificationAlert>(entity =>
        {
            entity.ToTable("NotificationAlerts");

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.LogDate).HasColumnName("log_date");
            entity.Property(x => x.Code).HasColumnName("code");
            entity.Property(x => x.Title).HasColumnName("title");
            entity.Property(x => x.Message).HasColumnName("message");
            entity.Property(x => x.Severity).HasColumnName("severity");
            entity.Property(x => x.IsRead).HasColumnName("is_read").HasDefaultValue(false);
            entity.Property(x => x.CreatedAtUtc).HasColumnName("created_at");

            entity.HasOne<User>().WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => new { x.UserId, x.Code, x.LogDate }, "UX_NotificationAlerts_DailyUnique").IsUnique();
            entity.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAtUtc }, "IX_NotificationAlerts_UserRead");
        });

        modelBuilder.Entity<DailySummary>(entity =>
        {
            entity.ToTable("DailySummaries", table =>
            {
                table.HasCheckConstraint("CK_DailySummaries_weight_kg", "weight_kg IS NULL OR weight_kg > 0");
                table.HasCheckConstraint("CK_DailySummaries_theoretical_weight_kg", "theoretical_weight_kg > 0");
                table.HasCheckConstraint("CK_DailySummaries_calories_in", "calories_in >= 0");
                table.HasCheckConstraint("CK_DailySummaries_protein_g", "protein_g >= 0");
                table.HasCheckConstraint("CK_DailySummaries_carbs_g", "carbs_g >= 0");
                table.HasCheckConstraint("CK_DailySummaries_fats_g", "fats_g >= 0");
            });

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.LogDate).HasColumnName("log_date");
            entity.Property(x => x.WeightKg).HasColumnName("weight_kg");
            entity.Property(x => x.TheoreticalWeightKg).HasColumnName("theoretical_weight_kg");
            entity.Property(x => x.TargetKcal).HasColumnName("target_kcal");
            entity.Property(x => x.CaloriesIn).HasColumnName("calories_in");
            entity.Property(x => x.ProteinGrams).HasColumnName("protein_g");
            entity.Property(x => x.CarbsGrams).HasColumnName("carbs_g");
            entity.Property(x => x.FatsGrams).HasColumnName("fats_g");
            entity.Property(x => x.SportDurationMin).HasColumnName("sport_duration_min").HasDefaultValue(0);
            entity.Property(x => x.SportKcalBurned).HasColumnName("sport_kcal_burned").HasDefaultValue(0);
            entity.Property(x => x.TdeeKcal).HasColumnName("tdee_kcal");
            entity.Property(x => x.DeficitKcal).HasColumnName("deficit_kcal");
            entity.Property(x => x.CreatedAtUtc).HasColumnName("created_at");

            entity.HasOne<User>().WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => new { x.UserId, x.LogDate }, "UX_DailySummaries_UserDate").IsUnique();
        });

        SeedData.Apply(modelBuilder);
    }
}
