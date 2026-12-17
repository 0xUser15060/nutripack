using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NutriTrack.Shared.Dtos;
using NutriTrack.Shared.Enums;
using NutriTrack.Shared.Validators;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Data;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Options;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Services;
using NutriTrack.Worker.Utils;
using Xunit;

namespace NutriTrack.Tests;

public sealed class FoodAndMealTests : IAsyncLifetime
{
    private static readonly Guid ChickenId = Guid.Parse("50000000-0000-0000-0000-000000000001");
    private static readonly Guid AlexId = Guid.Parse("10000000-0000-0000-0000-000000000001");

    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private AppDbContext _db = null!;
    private FoodService _foods = null!;
    private MealService _meals = null!;

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _db = new AppDbContext(options);
        await _db.Database.EnsureCreatedAsync();

        var foodRepository = new FoodRepository(_db);
        var ai = new AiNutritionClient(
            new HttpClient(),
            Options.Create(new AiOptions
            {
                Provider = "openai",
                Model = "gpt-4o-mini",
                BaseUrl = "https://api.openai.com/v1",
                ApiKey = "",
                TimeoutSeconds = 15
            }),
            NullLogger<AiNutritionClient>.Instance);

        _foods = new FoodService(foodRepository, ai);
        _meals = new MealService(new UserRepository(_db), foodRepository, new JournalRepository(_db));
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task Search_MatchesNameOrAlias_AndBlankQueryIsEmpty()
    {
        List<FoodReferenceOutput> matches = await _foods.SearchAsync("  CHICK ");
        List<FoodReferenceOutput> none = await _foods.SearchAsync("zzz-no-food");
        List<FoodReferenceOutput> blank = await _foods.SearchAsync("   ");

        Assert.Contains(matches, food => food.ID == ChickenId && food.CanonicalName == "Cooked chicken breast");
        Assert.Empty(none);
        Assert.Empty(blank);
    }

    [Fact]
    public async Task Estimate_ReturnsNullWithoutSavingWhenAiIsNotConfigured()
    {
        int before = await _db.FoodReferences.CountAsync();

        Assert.Null(await _foods.EstimateAsync("chiccken"));
        Assert.Equal(before, await _db.FoodReferences.CountAsync());
    }

    [Fact]
    public async Task AddMeal_UsesCatalogGrams_AndParisDay()
    {
        var eatenAt = new DateTime(2026, 1, 15, 23, 30, 0, DateTimeKind.Utc);
        MealOutput meal = await _meals.AddMealAsync(AlexId, new AddMealInput(eatenAt, [LocalChicken(100)]));

        MealItemOutput line = Assert.Single(meal.Items);
        Assert.Equal(ChickenId, line.FoodReferenceID);
        Assert.Equal("Cooked chicken breast", line.DisplayName);
        Assert.Equal(100, line.Grams);
        Assert.Equal(165, line.Kcal);
        Assert.Equal(31.0, line.ProteinGrams);
        Assert.Equal(0, line.CarbsGrams);
        Assert.Equal(3.6, line.FatsGrams);
        Assert.Equal(FoodDataSource.Local, line.Source);
        Assert.Equal(165, meal.TotalKcal);

        DateOnly logDate = await _db.DailyLogs
            .Where(log => log.UserId == AlexId)
            .Select(log => log.LogDate)
            .SingleAsync();
        Assert.Equal(new DateOnly(2026, 1, 16), logDate);
    }

    [Fact]
    public async Task AddMeal_CreatesFoodOnce_ThenReusesCanonicalNameOrAlias()
    {
        AddMealItemInput created = Entered("Rice cake", 80, 350, 7, 70, 4, FoodDataSource.Manual);
        await _meals.AddMealAsync(AlexId, new AddMealInput(null, [created]));
        MealOutput again = await _meals.AddMealAsync(AlexId, new AddMealInput(null, [created]));

        Assert.Equal(1, await _db.FoodReferences.CountAsync(food => food.CanonicalName == "Rice cake"));
        Assert.Equal(1, await _db.FoodAliases.CountAsync(alias => alias.AliasNormalized == "rice cake"));
        Assert.Equal(280, Assert.Single(again.Items).Kcal);

        int before = await _db.FoodReferences.CountAsync();
        MealOutput reused = await _meals.AddMealAsync(
            AlexId,
            new AddMealInput(null, [Entered("chicken", 50, 1, 1, 1, 1, FoodDataSource.Ai)]));

        Assert.Equal(before, await _db.FoodReferences.CountAsync());
        MealItemOutput line = Assert.Single(reused.Items);
        Assert.Equal(ChickenId, line.FoodReferenceID);
        Assert.Equal(FoodDataSource.Ai, line.Source);
        Assert.Equal(83, line.Kcal);
    }

    [Fact]
    public async Task UpdateGrams_RecalculatesFromTheLinkedFood()
    {
        MealOutput meal = await _meals.AddMealAsync(AlexId, new AddMealInput(null, [LocalChicken(100)]));
        Guid itemId = meal.Items[0].ID;

        MealItemOutput? updated = await _meals.UpdateMealItemAsync(AlexId, itemId, new UpdateMealItemInput(200));

        Assert.NotNull(updated);
        Assert.Equal(200, updated.Grams);
        Assert.Equal(330, updated.Kcal);
        Assert.Equal(62.0, updated.ProteinGrams);
        Assert.Equal(7.2, updated.FatsGrams);
    }

    [Fact]
    public async Task DeleteMeal_RemovesItems_AndHidesAnotherUsersMeal()
    {
        MealOutput meal = await _meals.AddMealAsync(AlexId, new AddMealInput(null, [LocalChicken(100)]));

        Assert.False(await _meals.DeleteMealAsync(Guid.NewGuid(), meal.ID));
        Assert.True(await _meals.DeleteMealAsync(AlexId, meal.ID));
        Assert.False(await _db.Meals.AnyAsync(row => row.Id == meal.ID));
        Assert.False(await _db.MealItems.AnyAsync(row => row.MealId == meal.ID));
        Assert.Null(await _meals.UpdateMealItemAsync(AlexId, meal.Items[0].ID, new UpdateMealItemInput(50)));
    }

    [Fact]
    public async Task AddMeal_ThrowsWhenTheCatalogFoodDoesNotExist()
    {
        AddMealItemInput missing = new(Guid.NewGuid(), null, 100, null, null, null, null, FoodDataSource.Local);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _meals.AddMealAsync(AlexId, new AddMealInput(null, [missing])));
    }

    [Fact]
    public async Task DeleteMealItem_RemovesTheLine_AndTheMealWhenItWasTheLastLine()
    {
        MealOutput meal = await _meals.AddMealAsync(AlexId, new AddMealInput(null, [LocalChicken(100), LocalChicken(50)]));
        Guid first = meal.Items[0].ID;
        Guid second = meal.Items[1].ID;

        Assert.False(await _meals.DeleteMealItemAsync(Guid.NewGuid(), first));
        Assert.True(await _meals.DeleteMealItemAsync(AlexId, first));
        Assert.True(await _db.Meals.AnyAsync(row => row.Id == meal.ID));
        Assert.False(await _db.MealItems.AnyAsync(row => row.Id == first));

        Assert.True(await _meals.DeleteMealItemAsync(AlexId, second));
        Assert.False(await _db.Meals.AnyAsync(row => row.Id == meal.ID));
    }

    [Fact]
    public async Task UpdateFood_KeepsEatenLines_AndRejectsANameAlreadyUsed()
    {
        MealOutput meal = await _meals.AddMealAsync(AlexId, new AddMealInput(null, [
            Entered("Rice cake", 80, 350, 7, 70, 4, FoodDataSource.Manual)
        ]));
        Guid foodId = meal.Items[0].FoodReferenceID!.Value;

        FoodUpdateResult updated = await _foods.UpdateAsync(foodId, new UpdateFoodInput("Rice cake", 100, 2, 20, 1));
        FoodUpdateResult conflict = await _foods.UpdateAsync(foodId, new UpdateFoodInput("chicken", 100, 2, 20, 1));
        MealItem stored = await _db.MealItems.SingleAsync(row => row.Id == meal.Items[0].ID);

        Assert.NotNull(updated.Food);
        Assert.Equal(100, updated.Food.KcalPer100g);
        Assert.True(conflict.Conflict);
        Assert.Null(conflict.Food);
        Assert.Equal(280, stored.Kcal);
        Assert.Equal(foodId, stored.FoodReferenceId);
    }

    [Fact]
    public async Task DeleteFood_ClearsTheLinkAndKeepsTheEatenLine()
    {
        MealOutput meal = await _meals.AddMealAsync(AlexId, new AddMealInput(null, [
            Entered("Rice cake", 80, 350, 7, 70, 4, FoodDataSource.Manual)
        ]));
        Guid foodId = meal.Items[0].FoodReferenceID!.Value;

        Assert.False(await _foods.DeleteAsync(Guid.NewGuid()));
        Assert.True(await _foods.DeleteAsync(foodId));

        MealItem stored = await _db.MealItems.SingleAsync(row => row.Id == meal.Items[0].ID);
        Assert.Null(stored.FoodReferenceId);
        Assert.Equal(280, stored.Kcal);
        Assert.False(await _db.FoodAliases.AnyAsync(alias => alias.FoodReferenceId == foodId));
    }

    [Fact]
    public async Task MarkAlertReadValidator_RejectsAnEmptyAlertId()
    {
        var validator = new MarkAlertReadInputValidator();

        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(new MarkAlertReadInput(Guid.Empty));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Alert id is required.");
    }

    private static AddMealItemInput LocalChicken(double grams)
        => new(ChickenId, null, grams, null, null, null, null, FoodDataSource.Local);

    private static AddMealItemInput Entered(
        string name,
        double grams,
        double kcal,
        double protein,
        double carbs,
        double fats,
        FoodDataSource source)
        => new(null, name, grams, kcal, protein, carbs, fats, source);
}
