using NutriTrack.Shared.Dtos;
using NutriTrack.Shared.Enums;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Utils;

namespace NutriTrack.Worker.Services;

public sealed class MealService : IMealService
{
    private readonly UserRepository _users;
    private readonly FoodRepository _foods;
    private readonly JournalRepository _journal;

    public MealService(UserRepository users, FoodRepository foods, JournalRepository journal)
    {
        _users = users;
        _foods = foods;
        _journal = journal;
    }

    public async Task<MealOutput> AddMealAsync(Guid userId, AddMealInput input, CancellationToken ct = default)
    {
        User? user = await _users.GetByIdAsync(userId, ct);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        DateTime eatenAt = NormalizeUtc(input.EatenAtUtc ?? DateTime.UtcNow);
        DateOnly logDate = Clock.ToLocalDate(eatenAt, user.TimeZoneId);

        DailyLog? log = await _journal.GetDailyLogAsync(user.Id, logDate, ct);
        if (log is null)
        {
            log = new DailyLog { UserId = user.Id, LogDate = logDate };
            _journal.AddDailyLog(log);
        }

        var pendingFoods = new Dictionary<string, FoodReference>(StringComparer.OrdinalIgnoreCase);
        var items = new List<MealItem>(input.Items.Count);
        foreach (AddMealItemInput line in input.Items)
        {
            FoodReference food = line.Source == FoodDataSource.Local
                ? await RequireCatalogFoodAsync(line.FoodReferenceID!.Value, ct)
                : await ResolveEnteredFoodAsync(line, pendingFoods, ct);

            string displayName = line.Source == FoodDataSource.Local
                ? food.CanonicalName
                : line.DisplayName!.Trim();

            items.Add(BuildItem(food, displayName, line.Grams, line.Source));
        }

        var meal = new Meal
        {
            DailyLogId = log.Id,
            EatenAtUtc = eatenAt,
            Items = items
        };
        _journal.AddMeal(meal);
        await _journal.SaveChangesAsync(ct);
        return ToOutput(meal);
    }

    public async Task<MealItemOutput?> UpdateMealItemAsync(
        Guid userId,
        Guid itemId,
        UpdateMealItemInput input,
        CancellationToken ct = default)
    {
        MealItem? item = await _journal.GetMealItemForUserAsync(userId, itemId, ct);
        if (item?.FoodReference is null)
            return null;

        ApplyNutrition(item, item.FoodReference, input.Grams);
        await _journal.SaveChangesAsync(ct);
        return ToItemOutput(item);
    }

    public async Task<bool> DeleteMealItemAsync(Guid userId, Guid itemId, CancellationToken ct = default)
    {
        MealItem? item = await _journal.GetMealItemForUserAsync(userId, itemId, ct);
        if (item?.Meal is null)
            return false;

        int others = await _journal.CountOtherItemsAsync(item.MealId, item.Id, ct);
        _journal.RemoveMealItem(item);
        if (others == 0)
            _journal.RemoveMeal(item.Meal);

        await _journal.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteMealAsync(Guid userId, Guid mealId, CancellationToken ct = default)
    {
        Meal? meal = await _journal.GetMealForUserAsync(userId, mealId, ct);
        if (meal is null)
            return false;

        _journal.RemoveMeal(meal);
        await _journal.SaveChangesAsync(ct);
        return true;
    }

    private async Task<FoodReference> RequireCatalogFoodAsync(Guid foodId, CancellationToken ct)
    {
        FoodReference? food = await _foods.GetByIdAsync(foodId, ct);
        if (food is null)
            throw new KeyNotFoundException("Food not found.");

        return food;
    }

    private async Task<FoodReference> ResolveEnteredFoodAsync(
        AddMealItemInput line,
        Dictionary<string, FoodReference> pendingFoods,
        CancellationToken ct)
    {
        string name = line.DisplayName!.Trim();
        if (pendingFoods.TryGetValue(name, out FoodReference? pending))
            return pending;

        FoodReference? existing = await _foods.FindByCanonicalNameAsync(name, ct);
        string alias = TextNormalizer.Normalize(name);
        if (existing is null && alias.Length > 0)
            existing = await _foods.FindByAliasAsync(alias, ct);
        if (existing is not null)
            return existing;

        var created = new FoodReference
        {
            CanonicalName = name,
            KcalPer100g = line.KcalPer100g ?? 0,
            ProteinPer100g = line.ProteinPer100g ?? 0,
            CarbsPer100g = line.CarbsPer100g ?? 0,
            FatsPer100g = line.FatsPer100g ?? 0
        };
        _foods.AddFoodReference(created);
        if (alias.Length > 0)
        {
            _foods.AddFoodAlias(new FoodAlias
            {
                FoodReferenceId = created.Id,
                AliasNormalized = alias
            });
        }

        pendingFoods[name] = created;
        return created;
    }

    private static MealItem BuildItem(FoodReference food, string displayName, double grams, FoodDataSource source)
    {
        var item = new MealItem
        {
            FoodReferenceId = food.Id,
            DisplayName = displayName,
            Source = source
        };
        ApplyNutrition(item, food, grams);
        return item;
    }

    private static void ApplyNutrition(MealItem item, FoodReference food, double grams)
    {
        double ratio = grams / 100.0;
        item.Grams = Math.Round(grams, 1);
        item.Kcal = (int)Math.Round(food.KcalPer100g * ratio, MidpointRounding.AwayFromZero);
        item.ProteinGrams = Math.Round(food.ProteinPer100g * ratio, 1, MidpointRounding.AwayFromZero);
        item.CarbsGrams = Math.Round(food.CarbsPer100g * ratio, 1, MidpointRounding.AwayFromZero);
        item.FatsGrams = Math.Round(food.FatsPer100g * ratio, 1, MidpointRounding.AwayFromZero);
    }

    private static DateTime NormalizeUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }

    private static MealOutput ToOutput(Meal meal)
    {
        List<MealItemOutput> items = meal.Items.Select(ToItemOutput).ToList();
        return new MealOutput(
            meal.Id,
            meal.EatenAtUtc,
            items.Sum(item => item.Kcal),
            items.Sum(item => item.ProteinGrams),
            items.Sum(item => item.CarbsGrams),
            items.Sum(item => item.FatsGrams),
            items);
    }

    private static MealItemOutput ToItemOutput(MealItem item)
        => new(
            item.Id,
            item.FoodReferenceId,
            item.DisplayName,
            item.Grams,
            item.Kcal,
            item.ProteinGrams,
            item.CarbsGrams,
            item.FatsGrams,
            item.Source);
}
