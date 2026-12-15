using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Enums;
using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Data;

public static class SeedData
{
    public static readonly Guid DefaultUserId = Guid.Parse("10000000-0000-0000-0000-000000000001");

    public static void Apply(ModelBuilder modelBuilder)
    {
        var seedTimestamp = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc);
        var defaultMeasurementId = Guid.Parse("20000000-0000-0000-0000-000000000001");
        var defaultGoalId = Guid.Parse("30000000-0000-0000-0000-000000000001");

        modelBuilder.Entity<User>().HasData(new User
        {
            Id = DefaultUserId,
            Username = "alex",
            Email = "alex@nutritrack.local",
            PasswordHash = "AQAAAAIAAYagAAAAELJHNWY86ksSCy8Pg1Wje+S4raiWjRIB8F79a1oCPBfb8UR9fsFzmti44JWJeGKRxA==",
            DisplayName = "Alex",
            Sex = BiologicalSex.Male,
            BirthDate = new DateOnly(2006, 5, 15),
            HeightCm = 172,
            TimeZoneId = "Europe/Paris",
            CreatedAtUtc = seedTimestamp,
            UpdatedAtUtc = seedTimestamp
        });

        modelBuilder.Entity<BodyMeasurement>().HasData(new BodyMeasurement
        {
            Id = defaultMeasurementId,
            UserId = DefaultUserId,
            MeasuredAtUtc = seedTimestamp,
            WeightKg = 82.0
        });

        // Male, 20 years, 82 kg, 172 cm, Moderate 1.55, Lose -500
        // BMR = 10*82 + 6.25*172 - 5*20 + 5 = 1800 | TDEE = 2790 | Target = 2290
        modelBuilder.Entity<Goal>().HasData(new Goal
        {
            Id = defaultGoalId,
            UserId = DefaultUserId,
            SexSnapshot = BiologicalSex.Male,
            AgeSnapshot = 20,
            WeightKgSnapshot = 82.0,
            HeightCmSnapshot = 172,
            ActivityLevel = ActivityLevel.Moderate,
            GoalType = GoalType.Lose,
            Bmr = 1800,
            Tdee = 2790,
            ActivityFactor = 1.55,
            CalorieDelta = -500,
            TargetKcal = 2290,
            TargetProteinGrams = 164.0,
            TargetCarbsGrams = 260.9,
            TargetFatsGrams = 65.6,
            IsActive = true,
            CreatedAtUtc = seedTimestamp
        });

        modelBuilder.Entity<ActivityCatalog>().HasData(
            new ActivityCatalog { Id = Guid.Parse("40000000-0000-0000-0000-000000000001"), Code = "walk_moderate", Label = "Brisk walk", Met = 3.5 },
            new ActivityCatalog { Id = Guid.Parse("40000000-0000-0000-0000-000000000002"), Code = "run_moderate", Label = "Running", Met = 8.0 },
            new ActivityCatalog { Id = Guid.Parse("40000000-0000-0000-0000-000000000003"), Code = "cycling_moderate", Label = "Moderate cycling", Met = 8.0 },
            new ActivityCatalog { Id = Guid.Parse("40000000-0000-0000-0000-000000000004"), Code = "strength_training", Label = "Strength training", Met = 6.0 },
            new ActivityCatalog { Id = Guid.Parse("40000000-0000-0000-0000-000000000005"), Code = "hiit", Label = "HIIT", Met = 10.0 },
            new ActivityCatalog { Id = Guid.Parse("40000000-0000-0000-0000-000000000006"), Code = "swimming", Label = "Swimming", Met = 7.0 },
            new ActivityCatalog { Id = Guid.Parse("40000000-0000-0000-0000-000000000007"), Code = "rowing", Label = "Rowing", Met = 7.0 },
            new ActivityCatalog { Id = Guid.Parse("40000000-0000-0000-0000-000000000008"), Code = "mobility", Label = "Mobility and stretching", Met = 2.5 }
        );

        var foods = new List<FoodReference>();
        var aliases = new List<FoodAlias>();
        int foodSeq = 1;
        int aliasSeq = 1;

        void AddFood(
            string canonicalName,
            double kcal,
            double protein,
            double carbs,
            double fats,
            double? gramsPerPiece,
            double? densityGPerMl,
            params string[] normalizedAliases)
        {
            var foodId = Guid.Parse($"50000000-0000-0000-0000-{foodSeq++:D12}");

            foods.Add(new FoodReference
            {
                Id = foodId,
                CanonicalName = canonicalName,
                KcalPer100g = kcal,
                ProteinPer100g = protein,
                CarbsPer100g = carbs,
                FatsPer100g = fats,
                GramsPerPiece = gramsPerPiece,
                DensityGPerMl = densityGPerMl
            });

            foreach (string alias in normalizedAliases)
            {
                aliases.Add(new FoodAlias
                {
                    Id = Guid.Parse($"60000000-0000-0000-0000-{aliasSeq++:D12}"),
                    FoodReferenceId = foodId,
                    AliasNormalized = alias
                });
            }
        }

        AddFood("Cooked chicken breast", 165, 31.0, 0.0, 3.6, 150, null, "chicken", "chicken breast", "cooked chicken");
        AddFood("Cooked lean ground beef", 137, 26.0, 0.0, 3.5, 125, null, "ground beef", "beef", "steak");
        AddFood("Cooked salmon fillet", 206, 22.0, 0.0, 13.0, 140, null, "salmon", "salmon fillet");
        AddFood("Canned tuna in water", 116, 26.0, 0.0, 1.0, 140, null, "tuna", "canned tuna");
        AddFood("Cooked cod fillet", 105, 23.0, 0.0, 0.9, 150, null, "cod", "white fish");
        AddFood("Sliced ham", 107, 21.0, 1.0, 2.0, 40, null, "ham", "ham slice");
        AddFood("Cooked whole egg", 145, 12.6, 0.7, 10.0, 60, null, "egg", "eggs", "whole egg");
        AddFood("Cooked egg white", 52, 11.0, 0.7, 0.2, 33, null, "egg white", "egg whites");

        AddFood("Plain nonfat skyr", 63, 11.0, 4.0, 0.2, 125, 1.03, "skyr");
        AddFood("Nonfat cottage cheese", 48, 8.0, 4.0, 0.2, 100, 1.03, "cottage cheese");
        AddFood("Plain yogurt", 61, 4.3, 4.7, 2.5, 125, 1.03, "yogurt", "plain yogurt");
        AddFood("Semi-skimmed milk", 46, 3.2, 4.8, 1.5, null, 1.03, "milk");
        AddFood("Swiss cheese", 382, 28.0, 0.5, 29.0, 30, null, "swiss cheese", "emmental");
        AddFood("Whey protein powder", 380, 78.0, 6.0, 4.5, 30, null, "whey", "protein powder");

        AddFood("Cooked white rice", 130, 2.7, 28.0, 0.3, null, null, "rice", "white rice", "cooked rice");
        AddFood("Cooked white pasta", 131, 5.0, 25.0, 1.1, null, null, "pasta", "spaghetti", "penne");
        AddFood("Oat flakes", 379, 13.2, 67.7, 6.5, null, null, "oats", "oat flakes", "porridge");
        AddFood("Whole wheat bread", 247, 9.0, 43.0, 3.2, 35, null, "bread", "whole wheat bread", "bread slice");
        AddFood("Cooked potato", 86, 1.7, 20.0, 0.1, 150, null, "potato", "potatoes");
        AddFood("Cooked sweet potato", 90, 2.0, 20.7, 0.1, 180, null, "sweet potato", "sweet potatoes");
        AddFood("Cooked green lentils", 116, 9.0, 20.0, 0.4, null, null, "lentils", "cooked lentils");

        AddFood("Banana", 89, 1.1, 22.8, 0.3, 120, null, "banana", "bananas");
        AddFood("Apple", 52, 0.3, 13.8, 0.2, 150, null, "apple", "apples");
        AddFood("Cooked broccoli", 35, 2.4, 7.2, 0.4, null, null, "broccoli");
        AddFood("Cooked green beans", 35, 1.9, 7.9, 0.1, null, null, "green beans");
        AddFood("Cooked zucchini", 17, 1.2, 3.1, 0.3, 200, null, "zucchini");
        AddFood("Tomato", 18, 0.9, 3.9, 0.2, 120, null, "tomato", "tomatoes");

        AddFood("Olive oil", 884, 0.0, 0.0, 100.0, 10, 0.91, "olive oil", "oil");
        AddFood("Peanut butter", 588, 25.0, 20.0, 50.0, 15, null, "peanut butter");
        AddFood("Almonds", 579, 21.2, 21.6, 49.9, 30, null, "almonds", "almond");
        AddFood("Dark chocolate 85%", 592, 11.0, 22.0, 49.0, 10, null, "dark chocolate", "chocolate");

        modelBuilder.Entity<FoodReference>().HasData(foods);
        modelBuilder.Entity<FoodAlias>().HasData(aliases);
    }
}
