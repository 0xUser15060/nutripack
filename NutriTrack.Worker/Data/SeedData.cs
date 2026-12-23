using Microsoft.EntityFrameworkCore;
using NutriTrack.Shared.Enums;
using NutriTrack.Worker.Domain;

namespace NutriTrack.Worker.Data;

public static class SeedData
{
    public static readonly Guid DefaultUserId = Guid.Parse("10000000-0000-0000-0000-000000000001");

    private static readonly Guid DefaultMeasurementId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid DefaultGoalId = Guid.Parse("30000000-0000-0000-0000-000000000001");
    private static readonly DateTime SeedTimestamp = new(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc);

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = DefaultUserId,
            Username = "alex",
            Email = "alex@nutritrack.local",
            // Local demo password: Demo1234!
            PasswordHash = "AQAAAAIAAYagAAAAEBA3GDjMrPrn9HBEIqgE1PxMtv6SdmpOr8LnjBZujid8SVRhGAC8ma0NO5L0kpf3rg==",
            Sex = BiologicalSex.Male,
            BirthDate = new DateOnly(2006, 5, 15),
            CreatedAtUtc = SeedTimestamp,
            UpdatedAtUtc = SeedTimestamp
        });

        modelBuilder.Entity<BodyMeasurement>().HasData(new BodyMeasurement
        {
            Id = DefaultMeasurementId,
            UserId = DefaultUserId,
            WeightKg = 82m,
            HeightCm = 172m,
            MeasuredAtUtc = SeedTimestamp
        });

        // Age 19 on the seed date, male, 82 kg, 172 cm.
        // BMR = 10*82 + 6.25*172 - 5*19 + 5 = 1805
        // TDEE = round(1805 * 1.2) + 0 sport = 2166 | Target (lose, -500) = 1666
        // Protein = 82*2.0 = 164 g | Fats = 82*0.8 = 65.6 g | Carbs = remaining kcal / 4 = 104.9 g
        modelBuilder.Entity<Goal>().HasData(new Goal
        {
            Id = DefaultGoalId,
            UserId = DefaultUserId,
            BodyMeasurementId = DefaultMeasurementId,
            ActivityLevel = ActivityLevel.Moderate,
            GoalType = GoalType.Lose,
            TargetWeightKg = 76m,
            TargetKcal = 1666,
            TargetProteinGrams = 164m,
            TargetCarbsGrams = 104.9m,
            TargetFatsGrams = 65.6m,
            IsActive = true,
            CreatedAtUtc = SeedTimestamp
        });

        modelBuilder.Entity<ActivityCatalog>().HasData(
            Activity(1, "walk_moderate", "Brisk walk", 3.5m),
            Activity(2, "run_moderate", "Running", 8.0m),
            Activity(3, "cycling_moderate", "Moderate cycling", 8.0m),
            Activity(4, "strength_training", "Strength training", 6.0m),
            Activity(5, "hiit", "HIIT", 10.0m),
            Activity(6, "swimming", "Swimming", 7.0m),
            Activity(7, "rowing", "Rowing", 7.0m),
            Activity(8, "mobility", "Mobility and stretching", 2.5m),
            Activity(9, "walk_slow", "Slow walk", 2.8m),
            Activity(10, "walk_very_brisk", "Very brisk walk", 5.5m),
            Activity(11, "nordic_walking", "Nordic walking", 4.3m),
            Activity(12, "hiking_moderate", "Hiking", 5.3m),
            Activity(13, "rucking", "Hiking with pack / rucking", 7.8m),
            Activity(14, "stair_climbing", "Stair climbing", 6.8m),
            Activity(15, "elliptical_moderate", "Elliptical trainer", 5.0m),
            Activity(16, "stationary_bike", "Stationary bike", 6.8m),
            Activity(17, "circuit_kettlebell", "Circuit training / kettlebells", 7.5m),
            Activity(18, "calisthenics_vigorous", "Calisthenics (vigorous)", 7.5m),
            Activity(19, "jump_rope", "Jump rope", 11.0m),
            Activity(20, "boxing_bag", "Boxing (punching bag)", 7.0m),
            Activity(21, "kickboxing", "Kickboxing", 7.3m),
            Activity(22, "rock_climbing", "Rock climbing", 5.8m),
            Activity(23, "bouldering", "Bouldering", 8.8m),
            Activity(24, "soccer_casual", "Football / Soccer", 7.0m),
            Activity(25, "basketball", "Basketball", 7.5m),
            Activity(26, "tennis_singles", "Tennis (singles)", 8.0m),
            Activity(27, "tennis_doubles", "Tennis (doubles)", 5.0m),
            Activity(28, "yoga_hatha", "Yoga (Hatha)", 2.3m),
            Activity(29, "yoga_vinyasa", "Yoga (Vinyasa)", 2.7m),
            Activity(30, "pilates", "Pilates", 2.8m));

        // All values are per 100 g.
        modelBuilder.Entity<FoodReference>().HasData(
            Food(1, "Cooked chicken breast", 165m, 31m, 0m, 3.6m),
            Food(2, "Cooked lean ground beef", 137m, 26m, 0m, 3.5m),
            Food(3, "Cooked salmon fillet", 206m, 22m, 0m, 13m),
            Food(4, "Canned tuna in water", 116m, 26m, 0m, 1m),
            Food(5, "Cooked cod fillet", 105m, 23m, 0m, 0.9m),
            Food(6, "Sliced ham", 107m, 21m, 1m, 2m),
            Food(7, "Cooked whole egg", 145m, 12.6m, 0.7m, 10m),
            Food(8, "Cooked egg white", 52m, 11m, 0.7m, 0.2m),
            Food(9, "Plain nonfat skyr", 63m, 11m, 4m, 0.2m),
            Food(10, "Nonfat cottage cheese", 48m, 8m, 4m, 0.2m),
            Food(11, "Plain yogurt", 61m, 4.3m, 4.7m, 2.5m),
            Food(12, "Semi-skimmed milk", 46m, 3.2m, 4.8m, 1.5m),
            Food(13, "Swiss cheese", 382m, 28m, 0.5m, 29m),
            Food(14, "Whey protein powder", 380m, 78m, 6m, 4.5m),
            Food(15, "Cooked white rice", 130m, 2.7m, 28m, 0.3m),
            Food(16, "Cooked white pasta", 131m, 5m, 25m, 1.1m),
            Food(17, "Oat flakes", 379m, 13.2m, 67.7m, 6.5m),
            Food(18, "Whole wheat bread", 247m, 9m, 43m, 3.2m),
            Food(19, "Cooked potato", 86m, 1.7m, 20m, 0.1m),
            Food(20, "Cooked sweet potato", 90m, 2m, 20.7m, 0.1m),
            Food(21, "Cooked green lentils", 116m, 9m, 20m, 0.4m),
            Food(22, "Banana", 89m, 1.1m, 22.8m, 0.3m),
            Food(23, "Apple", 52m, 0.3m, 13.8m, 0.2m),
            Food(24, "Cooked broccoli", 35m, 2.4m, 7.2m, 0.4m),
            Food(25, "Cooked green beans", 35m, 1.9m, 7.9m, 0.1m),
            Food(26, "Cooked zucchini", 17m, 1.2m, 3.1m, 0.3m),
            Food(27, "Tomato", 18m, 0.9m, 3.9m, 0.2m),
            Food(28, "Olive oil", 884m, 0m, 0m, 100m),
            Food(29, "Peanut butter", 588m, 25m, 20m, 50m),
            Food(30, "Almonds", 579m, 21.2m, 21.6m, 49.9m),
            Food(31, "Dark chocolate 85%", 592m, 11m, 22m, 49m),
            Food(32, "Cooked shrimp", 99m, 24m, 0.2m, 1m),
            Food(33, "Canned sardines in oil", 208m, 25m, 0m, 11m),
            Food(34, "Mozzarella", 300m, 22.2m, 2.2m, 22.4m),
            Food(35, "Firm tofu", 144m, 17.3m, 2.8m, 8.7m),
            Food(36, "Seitan", 153m, 25.9m, 7.1m, 3.5m),
            Food(37, "Cooked edamame", 121m, 11.9m, 8.9m, 5.2m),
            Food(38, "Cooked chickpeas", 164m, 8.9m, 27.4m, 2.6m),
            Food(39, "Cooked black beans", 132m, 8.9m, 23.7m, 0.5m),
            Food(40, "Cooked brown rice", 123m, 2.7m, 25.6m, 1m),
            Food(41, "Cooked quinoa", 120m, 4.4m, 21.3m, 1.9m),
            Food(42, "Avocado", 160m, 2m, 8.5m, 14.7m),
            Food(43, "Strawberries", 32m, 0.7m, 7.7m, 0.3m),
            Food(44, "Blueberries", 57m, 0.7m, 14.5m, 0.3m),
            Food(45, "Raw spinach", 23m, 2.9m, 3.6m, 0.4m),
            Food(46, "Chia seeds", 486m, 16.5m, 42.1m, 30.7m),
            Food(47, "Honey", 304m, 0.3m, 82.4m, 0m),
            Food(48, "Plain 0% Greek yogurt", 59m, 10.2m, 3.6m, 0.7m),
            Food(49, "Plain whole milk Greek yogurt", 97m, 9.0m, 3.6m, 5.0m),
            Food(50, "Plain 10% Greek-style yogurt", 113m, 3.5m, 2.2m, 10.0m),
            Food(51, "Plain 0% yogurt", 45m, 4.5m, 4.8m, 0.2m),
            Food(52, "Fruit yogurt", 95m, 3.5m, 14.0m, 2.5m),
            Food(53, "Plain soy yogurt", 49m, 4.0m, 2.1m, 2.3m),
            Food(54, "Low-fat fromage blanc 0%", 48m, 7.3m, 4.2m, 0.1m),
            Food(55, "High-protein chocolate pudding", 76m, 10.0m, 7.8m, 1.5m),
            Food(56, "Whole milk", 61m, 3.3m, 4.6m, 3.2m),
            Food(57, "Skimmed milk", 34m, 3.4m, 4.9m, 0.1m),
            Food(58, "Chocolate milk", 83m, 3.2m, 10.3m, 3.3m),
            Food(59, "Unsweetened almond milk", 15m, 0.6m, 0.3m, 1.2m),
            Food(60, "Unsweetened oat milk", 46m, 1.0m, 7.0m, 1.5m),
            Food(61, "Unsweetened soy milk", 41m, 3.6m, 1.3m, 2.1m),
            Food(62, "Plain kefir", 63m, 3.3m, 4.7m, 3.5m),
            Food(63, "Whey isolate powder", 365m, 85.0m, 2.0m, 1.0m),
            Food(64, "Casein protein powder", 350m, 74.0m, 5.8m, 2.5m),
            Food(65, "Plant-based protein powder", 385m, 75.0m, 6.0m, 6.5m),
            Food(66, "Ready-to-drink protein shake", 65m, 10.0m, 4.5m, 0.5m),
            Food(67, "Prepared whey shake with semi-skimmed milk", 82m, 11.2m, 4.9m, 1.8m),
            Food(68, "Protein bar", 360m, 33.0m, 30.0m, 12.0m),
            Food(69, "Chocolate oat cereal bar", 420m, 6.5m, 65.0m, 14.0m),
            Food(70, "Sugar-free muesli", 340m, 9.0m, 64.0m, 4.5m),
            Food(71, "Fruit and nut muesli", 370m, 9.0m, 62.0m, 8.5m),
            Food(72, "Chocolate muesli", 415m, 9.0m, 64.0m, 12.5m),
            Food(73, "Crunchy granola", 470m, 9.0m, 60.0m, 20.0m),
            Food(74, "Corn flakes", 375m, 7.5m, 84.0m, 1.0m),
            Food(75, "Cream of rice (dry)", 365m, 6.5m, 80.0m, 0.7m),
            Food(76, "White baguette", 275m, 9.0m, 56.0m, 1.2m),
            Food(77, "Whole wheat tortilla wrap", 300m, 8.5m, 50.0m, 7.0m),
            Food(78, "Dark chocolate 70%", 598m, 7.8m, 45.9m, 42.6m),
            Food(79, "Dark chocolate 90%", 592m, 10.0m, 14.0m, 55.0m),
            Food(80, "Milk chocolate", 535m, 7.7m, 59.4m, 29.7m),
            Food(81, "White chocolate", 539m, 5.9m, 59.2m, 32.1m),
            Food(82, "Unsweetened cocoa powder", 228m, 19.6m, 57.9m, 13.7m),
            Food(83, "Hazelnut cocoa spread", 539m, 6.3m, 57.5m, 30.9m),
            Food(84, "Strawberry jam", 250m, 0.5m, 61.0m, 0.2m),
            Food(85, "Maple syrup", 260m, 0m, 67.0m, 0.1m),
            Food(86, "Cooked turkey breast", 135m, 30.0m, 0m, 1.0m),
            Food(87, "Cooked chicken thigh", 209m, 26.0m, 0m, 10.9m),
            Food(88, "Cooked pork tenderloin", 143m, 26.2m, 0m, 3.5m),
            Food(89, "Cooked lean beef steak", 179m, 27.0m, 0m, 7.5m),
            Food(90, "Smoked salmon", 180m, 22.0m, 0m, 10.0m),
            Food(91, "Canned mackerel in water", 156m, 23.0m, 0m, 6.8m),
            Food(92, "Feta cheese", 265m, 14.2m, 4.1m, 21.3m),
            Food(93, "Cheddar cheese", 403m, 24.9m, 1.3m, 33.1m),
            Food(94, "Parmesan cheese", 431m, 38.5m, 4.1m, 28.6m),
            Food(95, "Ricotta cheese", 174m, 11.3m, 3.0m, 13.0m),
            Food(96, "Cooked whole wheat pasta", 124m, 5.3m, 26.5m, 0.5m),
            Food(97, "Cooked couscous", 112m, 3.8m, 23.2m, 0.2m),
            Food(98, "Cooked red kidney beans", 127m, 8.7m, 22.8m, 0.5m),
            Food(99, "Butter", 717m, 0.9m, 0.1m, 81.1m),
            Food(100, "Rapeseed oil", 884m, 0m, 0m, 100m));
    }

    private static ActivityCatalog Activity(int number, string code, string label, decimal met)
        => new()
        {
            Id = Guid.Parse($"40000000-0000-0000-0000-{number:D12}"),
            Code = code,
            Label = label,
            Met = met
        };

    private static FoodReference Food(int number, string name, decimal kcal, decimal protein, decimal carbs, decimal fats)
        => new()
        {
            Id = Guid.Parse($"50000000-0000-0000-0000-{number:D12}"),
            CanonicalName = name,
            KcalPer100g = kcal,
            ProteinPer100g = protein,
            CarbsPer100g = carbs,
            FatsPer100g = fats
        };
}
