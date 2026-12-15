using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NutriTrack.Worker.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActivityCatalogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Label = table.Column<string>(type: "TEXT", nullable: false),
                    Met = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityCatalogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FoodReferences",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CanonicalName = table.Column<string>(type: "TEXT", nullable: false),
                    KcalPer100g = table.Column<double>(type: "REAL", nullable: false),
                    ProteinPer100g = table.Column<double>(type: "REAL", nullable: false),
                    CarbsPer100g = table.Column<double>(type: "REAL", nullable: false),
                    FatsPer100g = table.Column<double>(type: "REAL", nullable: false),
                    GramsPerPiece = table.Column<double>(type: "REAL", nullable: true),
                    DensityGPerMl = table.Column<double>(type: "REAL", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodReferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", nullable: false),
                    Sex = table.Column<string>(type: "TEXT", nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    HeightCm = table.Column<double>(type: "REAL", nullable: false),
                    TimeZoneId = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FoodAliases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FoodReferenceId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AliasNormalized = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodAliases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FoodAliases_FoodReferences_FoodReferenceId",
                        column: x => x.FoodReferenceId,
                        principalTable: "FoodReferences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BodyMeasurements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    MeasuredAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    WeightKg = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BodyMeasurements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BodyMeasurements_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DailyLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    LogDate = table.Column<DateOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Goals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    SexSnapshot = table.Column<string>(type: "TEXT", nullable: false),
                    AgeSnapshot = table.Column<int>(type: "INTEGER", nullable: false),
                    WeightKgSnapshot = table.Column<double>(type: "REAL", nullable: false),
                    HeightCmSnapshot = table.Column<double>(type: "REAL", nullable: false),
                    ActivityLevel = table.Column<string>(type: "TEXT", nullable: false),
                    GoalType = table.Column<string>(type: "TEXT", nullable: false),
                    Bmr = table.Column<int>(type: "INTEGER", nullable: false),
                    Tdee = table.Column<int>(type: "INTEGER", nullable: false),
                    ActivityFactor = table.Column<double>(type: "REAL", nullable: false),
                    CalorieDelta = table.Column<int>(type: "INTEGER", nullable: false),
                    TargetKcal = table.Column<int>(type: "INTEGER", nullable: false),
                    TargetProteinGrams = table.Column<double>(type: "REAL", nullable: false),
                    TargetCarbsGrams = table.Column<double>(type: "REAL", nullable: false),
                    TargetFatsGrams = table.Column<double>(type: "REAL", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Goals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Goals_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NotificationAlerts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    LogDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Message = table.Column<string>(type: "TEXT", nullable: false),
                    Severity = table.Column<string>(type: "TEXT", nullable: false),
                    IsRead = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationAlerts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotificationAlerts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Meals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    DailyLogId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RawText = table.Column<string>(type: "TEXT", nullable: false),
                    EatenAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Source = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Meals_DailyLogs_DailyLogId",
                        column: x => x.DailyLogId,
                        principalTable: "DailyLogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Workouts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    DailyLogId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ActivityCode = table.Column<string>(type: "TEXT", nullable: false),
                    Label = table.Column<string>(type: "TEXT", nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DurationMin = table.Column<int>(type: "INTEGER", nullable: false),
                    Met = table.Column<double>(type: "REAL", nullable: false),
                    WeightKgUsed = table.Column<double>(type: "REAL", nullable: false),
                    KcalBurned = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workouts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Workouts_DailyLogs_DailyLogId",
                        column: x => x.DailyLogId,
                        principalTable: "DailyLogs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MealItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MealId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FoodReferenceId = table.Column<Guid>(type: "TEXT", nullable: true),
                    DisplayName = table.Column<string>(type: "TEXT", nullable: false),
                    Quantity = table.Column<double>(type: "REAL", nullable: false),
                    Unit = table.Column<string>(type: "TEXT", nullable: false),
                    Grams = table.Column<double>(type: "REAL", nullable: false),
                    Kcal = table.Column<int>(type: "INTEGER", nullable: false),
                    ProteinGrams = table.Column<double>(type: "REAL", nullable: false),
                    CarbsGrams = table.Column<double>(type: "REAL", nullable: false),
                    FatsGrams = table.Column<double>(type: "REAL", nullable: false),
                    NeedsReview = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MealItems_FoodReferences_FoodReferenceId",
                        column: x => x.FoodReferenceId,
                        principalTable: "FoodReferences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MealItems_Meals_MealId",
                        column: x => x.MealId,
                        principalTable: "Meals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ActivityCatalogs",
                columns: new[] { "Id", "Code", "Label", "Met" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000000000001"), "walk_moderate", "Brisk walk", 3.5 },
                    { new Guid("40000000-0000-0000-0000-000000000002"), "run_moderate", "Running", 8.0 },
                    { new Guid("40000000-0000-0000-0000-000000000003"), "cycling_moderate", "Moderate cycling", 8.0 },
                    { new Guid("40000000-0000-0000-0000-000000000004"), "strength_training", "Strength training", 6.0 },
                    { new Guid("40000000-0000-0000-0000-000000000005"), "hiit", "HIIT", 10.0 },
                    { new Guid("40000000-0000-0000-0000-000000000006"), "swimming", "Swimming", 7.0 },
                    { new Guid("40000000-0000-0000-0000-000000000007"), "rowing", "Rowing", 7.0 },
                    { new Guid("40000000-0000-0000-0000-000000000008"), "mobility", "Mobility and stretching", 2.5 }
                });

            migrationBuilder.InsertData(
                table: "FoodReferences",
                columns: new[] { "Id", "CanonicalName", "CarbsPer100g", "DensityGPerMl", "FatsPer100g", "GramsPerPiece", "KcalPer100g", "ProteinPer100g" },
                values: new object[,]
                {
                    { new Guid("50000000-0000-0000-0000-000000000001"), "Cooked chicken breast", 0.0, null, 3.6000000000000001, 150.0, 165.0, 31.0 },
                    { new Guid("50000000-0000-0000-0000-000000000002"), "Cooked lean ground beef", 0.0, null, 3.5, 125.0, 137.0, 26.0 },
                    { new Guid("50000000-0000-0000-0000-000000000003"), "Cooked salmon fillet", 0.0, null, 13.0, 140.0, 206.0, 22.0 },
                    { new Guid("50000000-0000-0000-0000-000000000004"), "Canned tuna in water", 0.0, null, 1.0, 140.0, 116.0, 26.0 },
                    { new Guid("50000000-0000-0000-0000-000000000005"), "Cooked cod fillet", 0.0, null, 0.90000000000000002, 150.0, 105.0, 23.0 },
                    { new Guid("50000000-0000-0000-0000-000000000006"), "Sliced ham", 1.0, null, 2.0, 40.0, 107.0, 21.0 },
                    { new Guid("50000000-0000-0000-0000-000000000007"), "Cooked whole egg", 0.69999999999999996, null, 10.0, 60.0, 145.0, 12.6 },
                    { new Guid("50000000-0000-0000-0000-000000000008"), "Cooked egg white", 0.69999999999999996, null, 0.20000000000000001, 33.0, 52.0, 11.0 },
                    { new Guid("50000000-0000-0000-0000-000000000009"), "Plain nonfat skyr", 4.0, 1.03, 0.20000000000000001, 125.0, 63.0, 11.0 },
                    { new Guid("50000000-0000-0000-0000-000000000010"), "Nonfat cottage cheese", 4.0, 1.03, 0.20000000000000001, 100.0, 48.0, 8.0 },
                    { new Guid("50000000-0000-0000-0000-000000000011"), "Plain yogurt", 4.7000000000000002, 1.03, 2.5, 125.0, 61.0, 4.2999999999999998 },
                    { new Guid("50000000-0000-0000-0000-000000000012"), "Semi-skimmed milk", 4.7999999999999998, 1.03, 1.5, null, 46.0, 3.2000000000000002 },
                    { new Guid("50000000-0000-0000-0000-000000000013"), "Swiss cheese", 0.5, null, 29.0, 30.0, 382.0, 28.0 },
                    { new Guid("50000000-0000-0000-0000-000000000014"), "Whey protein powder", 6.0, null, 4.5, 30.0, 380.0, 78.0 },
                    { new Guid("50000000-0000-0000-0000-000000000015"), "Cooked white rice", 28.0, null, 0.29999999999999999, null, 130.0, 2.7000000000000002 },
                    { new Guid("50000000-0000-0000-0000-000000000016"), "Cooked white pasta", 25.0, null, 1.1000000000000001, null, 131.0, 5.0 },
                    { new Guid("50000000-0000-0000-0000-000000000017"), "Oat flakes", 67.700000000000003, null, 6.5, null, 379.0, 13.199999999999999 },
                    { new Guid("50000000-0000-0000-0000-000000000018"), "Whole wheat bread", 43.0, null, 3.2000000000000002, 35.0, 247.0, 9.0 },
                    { new Guid("50000000-0000-0000-0000-000000000019"), "Cooked potato", 20.0, null, 0.10000000000000001, 150.0, 86.0, 1.7 },
                    { new Guid("50000000-0000-0000-0000-000000000020"), "Cooked sweet potato", 20.699999999999999, null, 0.10000000000000001, 180.0, 90.0, 2.0 },
                    { new Guid("50000000-0000-0000-0000-000000000021"), "Cooked green lentils", 20.0, null, 0.40000000000000002, null, 116.0, 9.0 },
                    { new Guid("50000000-0000-0000-0000-000000000022"), "Banana", 22.800000000000001, null, 0.29999999999999999, 120.0, 89.0, 1.1000000000000001 },
                    { new Guid("50000000-0000-0000-0000-000000000023"), "Apple", 13.800000000000001, null, 0.20000000000000001, 150.0, 52.0, 0.29999999999999999 },
                    { new Guid("50000000-0000-0000-0000-000000000024"), "Cooked broccoli", 7.2000000000000002, null, 0.40000000000000002, null, 35.0, 2.3999999999999999 },
                    { new Guid("50000000-0000-0000-0000-000000000025"), "Cooked green beans", 7.9000000000000004, null, 0.10000000000000001, null, 35.0, 1.8999999999999999 },
                    { new Guid("50000000-0000-0000-0000-000000000026"), "Cooked zucchini", 3.1000000000000001, null, 0.29999999999999999, 200.0, 17.0, 1.2 },
                    { new Guid("50000000-0000-0000-0000-000000000027"), "Tomato", 3.8999999999999999, null, 0.20000000000000001, 120.0, 18.0, 0.90000000000000002 },
                    { new Guid("50000000-0000-0000-0000-000000000028"), "Olive oil", 0.0, 0.91000000000000003, 100.0, 10.0, 884.0, 0.0 },
                    { new Guid("50000000-0000-0000-0000-000000000029"), "Peanut butter", 20.0, null, 50.0, 15.0, 588.0, 25.0 },
                    { new Guid("50000000-0000-0000-0000-000000000030"), "Almonds", 21.600000000000001, null, 49.899999999999999, 30.0, 579.0, 21.199999999999999 },
                    { new Guid("50000000-0000-0000-0000-000000000031"), "Dark chocolate 85%", 22.0, null, 49.0, 10.0, 592.0, 11.0 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "BirthDate", "CreatedAtUtc", "DisplayName", "HeightCm", "Sex", "TimeZoneId", "UpdatedAtUtc" },
                values: new object[] { new Guid("10000000-0000-0000-0000-000000000001"), new DateOnly(2006, 5, 15), new DateTime(2026, 1, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Alex", 172.0, "Male", "Europe/Paris", new DateTime(2026, 1, 1, 8, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "BodyMeasurements",
                columns: new[] { "Id", "MeasuredAtUtc", "UserId", "WeightKg" },
                values: new object[] { new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2026, 1, 1, 8, 0, 0, 0, DateTimeKind.Utc), new Guid("10000000-0000-0000-0000-000000000001"), 82.0 });

            migrationBuilder.InsertData(
                table: "FoodAliases",
                columns: new[] { "Id", "AliasNormalized", "FoodReferenceId" },
                values: new object[,]
                {
                    { new Guid("60000000-0000-0000-0000-000000000001"), "chicken", new Guid("50000000-0000-0000-0000-000000000001") },
                    { new Guid("60000000-0000-0000-0000-000000000002"), "chicken breast", new Guid("50000000-0000-0000-0000-000000000001") },
                    { new Guid("60000000-0000-0000-0000-000000000003"), "cooked chicken", new Guid("50000000-0000-0000-0000-000000000001") },
                    { new Guid("60000000-0000-0000-0000-000000000004"), "ground beef", new Guid("50000000-0000-0000-0000-000000000002") },
                    { new Guid("60000000-0000-0000-0000-000000000005"), "beef", new Guid("50000000-0000-0000-0000-000000000002") },
                    { new Guid("60000000-0000-0000-0000-000000000006"), "steak", new Guid("50000000-0000-0000-0000-000000000002") },
                    { new Guid("60000000-0000-0000-0000-000000000007"), "salmon", new Guid("50000000-0000-0000-0000-000000000003") },
                    { new Guid("60000000-0000-0000-0000-000000000008"), "salmon fillet", new Guid("50000000-0000-0000-0000-000000000003") },
                    { new Guid("60000000-0000-0000-0000-000000000009"), "tuna", new Guid("50000000-0000-0000-0000-000000000004") },
                    { new Guid("60000000-0000-0000-0000-000000000010"), "canned tuna", new Guid("50000000-0000-0000-0000-000000000004") },
                    { new Guid("60000000-0000-0000-0000-000000000011"), "cod", new Guid("50000000-0000-0000-0000-000000000005") },
                    { new Guid("60000000-0000-0000-0000-000000000012"), "white fish", new Guid("50000000-0000-0000-0000-000000000005") },
                    { new Guid("60000000-0000-0000-0000-000000000013"), "ham", new Guid("50000000-0000-0000-0000-000000000006") },
                    { new Guid("60000000-0000-0000-0000-000000000014"), "ham slice", new Guid("50000000-0000-0000-0000-000000000006") },
                    { new Guid("60000000-0000-0000-0000-000000000015"), "egg", new Guid("50000000-0000-0000-0000-000000000007") },
                    { new Guid("60000000-0000-0000-0000-000000000016"), "eggs", new Guid("50000000-0000-0000-0000-000000000007") },
                    { new Guid("60000000-0000-0000-0000-000000000017"), "whole egg", new Guid("50000000-0000-0000-0000-000000000007") },
                    { new Guid("60000000-0000-0000-0000-000000000018"), "egg white", new Guid("50000000-0000-0000-0000-000000000008") },
                    { new Guid("60000000-0000-0000-0000-000000000019"), "egg whites", new Guid("50000000-0000-0000-0000-000000000008") },
                    { new Guid("60000000-0000-0000-0000-000000000020"), "skyr", new Guid("50000000-0000-0000-0000-000000000009") },
                    { new Guid("60000000-0000-0000-0000-000000000021"), "cottage cheese", new Guid("50000000-0000-0000-0000-000000000010") },
                    { new Guid("60000000-0000-0000-0000-000000000022"), "yogurt", new Guid("50000000-0000-0000-0000-000000000011") },
                    { new Guid("60000000-0000-0000-0000-000000000023"), "plain yogurt", new Guid("50000000-0000-0000-0000-000000000011") },
                    { new Guid("60000000-0000-0000-0000-000000000024"), "milk", new Guid("50000000-0000-0000-0000-000000000012") },
                    { new Guid("60000000-0000-0000-0000-000000000025"), "swiss cheese", new Guid("50000000-0000-0000-0000-000000000013") },
                    { new Guid("60000000-0000-0000-0000-000000000026"), "emmental", new Guid("50000000-0000-0000-0000-000000000013") },
                    { new Guid("60000000-0000-0000-0000-000000000027"), "whey", new Guid("50000000-0000-0000-0000-000000000014") },
                    { new Guid("60000000-0000-0000-0000-000000000028"), "protein powder", new Guid("50000000-0000-0000-0000-000000000014") },
                    { new Guid("60000000-0000-0000-0000-000000000029"), "rice", new Guid("50000000-0000-0000-0000-000000000015") },
                    { new Guid("60000000-0000-0000-0000-000000000030"), "white rice", new Guid("50000000-0000-0000-0000-000000000015") },
                    { new Guid("60000000-0000-0000-0000-000000000031"), "cooked rice", new Guid("50000000-0000-0000-0000-000000000015") },
                    { new Guid("60000000-0000-0000-0000-000000000032"), "pasta", new Guid("50000000-0000-0000-0000-000000000016") },
                    { new Guid("60000000-0000-0000-0000-000000000033"), "spaghetti", new Guid("50000000-0000-0000-0000-000000000016") },
                    { new Guid("60000000-0000-0000-0000-000000000034"), "penne", new Guid("50000000-0000-0000-0000-000000000016") },
                    { new Guid("60000000-0000-0000-0000-000000000035"), "oats", new Guid("50000000-0000-0000-0000-000000000017") },
                    { new Guid("60000000-0000-0000-0000-000000000036"), "oat flakes", new Guid("50000000-0000-0000-0000-000000000017") },
                    { new Guid("60000000-0000-0000-0000-000000000037"), "porridge", new Guid("50000000-0000-0000-0000-000000000017") },
                    { new Guid("60000000-0000-0000-0000-000000000038"), "bread", new Guid("50000000-0000-0000-0000-000000000018") },
                    { new Guid("60000000-0000-0000-0000-000000000039"), "whole wheat bread", new Guid("50000000-0000-0000-0000-000000000018") },
                    { new Guid("60000000-0000-0000-0000-000000000040"), "bread slice", new Guid("50000000-0000-0000-0000-000000000018") },
                    { new Guid("60000000-0000-0000-0000-000000000041"), "potato", new Guid("50000000-0000-0000-0000-000000000019") },
                    { new Guid("60000000-0000-0000-0000-000000000042"), "potatoes", new Guid("50000000-0000-0000-0000-000000000019") },
                    { new Guid("60000000-0000-0000-0000-000000000043"), "sweet potato", new Guid("50000000-0000-0000-0000-000000000020") },
                    { new Guid("60000000-0000-0000-0000-000000000044"), "sweet potatoes", new Guid("50000000-0000-0000-0000-000000000020") },
                    { new Guid("60000000-0000-0000-0000-000000000045"), "lentils", new Guid("50000000-0000-0000-0000-000000000021") },
                    { new Guid("60000000-0000-0000-0000-000000000046"), "cooked lentils", new Guid("50000000-0000-0000-0000-000000000021") },
                    { new Guid("60000000-0000-0000-0000-000000000047"), "banana", new Guid("50000000-0000-0000-0000-000000000022") },
                    { new Guid("60000000-0000-0000-0000-000000000048"), "bananas", new Guid("50000000-0000-0000-0000-000000000022") },
                    { new Guid("60000000-0000-0000-0000-000000000049"), "apple", new Guid("50000000-0000-0000-0000-000000000023") },
                    { new Guid("60000000-0000-0000-0000-000000000050"), "apples", new Guid("50000000-0000-0000-0000-000000000023") },
                    { new Guid("60000000-0000-0000-0000-000000000051"), "broccoli", new Guid("50000000-0000-0000-0000-000000000024") },
                    { new Guid("60000000-0000-0000-0000-000000000052"), "green beans", new Guid("50000000-0000-0000-0000-000000000025") },
                    { new Guid("60000000-0000-0000-0000-000000000053"), "zucchini", new Guid("50000000-0000-0000-0000-000000000026") },
                    { new Guid("60000000-0000-0000-0000-000000000054"), "tomato", new Guid("50000000-0000-0000-0000-000000000027") },
                    { new Guid("60000000-0000-0000-0000-000000000055"), "tomatoes", new Guid("50000000-0000-0000-0000-000000000027") },
                    { new Guid("60000000-0000-0000-0000-000000000056"), "olive oil", new Guid("50000000-0000-0000-0000-000000000028") },
                    { new Guid("60000000-0000-0000-0000-000000000057"), "oil", new Guid("50000000-0000-0000-0000-000000000028") },
                    { new Guid("60000000-0000-0000-0000-000000000058"), "peanut butter", new Guid("50000000-0000-0000-0000-000000000029") },
                    { new Guid("60000000-0000-0000-0000-000000000059"), "almonds", new Guid("50000000-0000-0000-0000-000000000030") },
                    { new Guid("60000000-0000-0000-0000-000000000060"), "almond", new Guid("50000000-0000-0000-0000-000000000030") },
                    { new Guid("60000000-0000-0000-0000-000000000061"), "dark chocolate", new Guid("50000000-0000-0000-0000-000000000031") },
                    { new Guid("60000000-0000-0000-0000-000000000062"), "chocolate", new Guid("50000000-0000-0000-0000-000000000031") }
                });

            migrationBuilder.InsertData(
                table: "Goals",
                columns: new[] { "Id", "ActivityFactor", "ActivityLevel", "AgeSnapshot", "Bmr", "CalorieDelta", "CreatedAtUtc", "GoalType", "HeightCmSnapshot", "IsActive", "SexSnapshot", "TargetCarbsGrams", "TargetFatsGrams", "TargetKcal", "TargetProteinGrams", "Tdee", "UserId", "WeightKgSnapshot" },
                values: new object[] { new Guid("30000000-0000-0000-0000-000000000001"), 1.55, "Moderate", 20, 1800, -500, new DateTime(2026, 1, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Lose", 172.0, true, "Male", 260.89999999999998, 65.599999999999994, 2290, 164.0, 2790, new Guid("10000000-0000-0000-0000-000000000001"), 82.0 });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityCatalogs_Code",
                table: "ActivityCatalogs",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BodyMeasurements_UserId",
                table: "BodyMeasurements",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyLogs_UserId_LogDate",
                table: "DailyLogs",
                columns: new[] { "UserId", "LogDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FoodAliases_AliasNormalized",
                table: "FoodAliases",
                column: "AliasNormalized",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FoodAliases_FoodReferenceId",
                table: "FoodAliases",
                column: "FoodReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodReferences_CanonicalName",
                table: "FoodReferences",
                column: "CanonicalName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Goals_UserId",
                table: "Goals",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MealItems_FoodReferenceId",
                table: "MealItems",
                column: "FoodReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_MealItems_MealId",
                table: "MealItems",
                column: "MealId");

            migrationBuilder.CreateIndex(
                name: "IX_Meals_DailyLogId",
                table: "Meals",
                column: "DailyLogId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationAlerts_UserId_Code_LogDate",
                table: "NotificationAlerts",
                columns: new[] { "UserId", "Code", "LogDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Workouts_DailyLogId",
                table: "Workouts",
                column: "DailyLogId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityCatalogs");

            migrationBuilder.DropTable(
                name: "BodyMeasurements");

            migrationBuilder.DropTable(
                name: "FoodAliases");

            migrationBuilder.DropTable(
                name: "Goals");

            migrationBuilder.DropTable(
                name: "MealItems");

            migrationBuilder.DropTable(
                name: "NotificationAlerts");

            migrationBuilder.DropTable(
                name: "Workouts");

            migrationBuilder.DropTable(
                name: "FoodReferences");

            migrationBuilder.DropTable(
                name: "Meals");

            migrationBuilder.DropTable(
                name: "DailyLogs");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
