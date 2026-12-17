using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Repositories;
using NutriTrack.Worker.Utils;

namespace NutriTrack.Worker.Services;

public sealed class FoodService : IFoodService
{
    private readonly FoodRepository _foods;
    private readonly AiNutritionClient _ai;

    public FoodService(FoodRepository foods, AiNutritionClient ai)
    {
        _foods = foods;
        _ai = ai;
    }

    public async Task<List<FoodReferenceOutput>> SearchAsync(string? query, CancellationToken ct = default)
    {
        string term = TextNormalizer.Normalize(query ?? string.Empty);
        if (term.Length == 0)
            return [];

        List<FoodReference> foods = await _foods.SearchAsync(term, ct);
        return foods.Select(ToOutput).ToList();
    }

    public async Task<FoodEstimateOutput?> EstimateAsync(string name, CancellationToken ct = default)
    {
        AiFoodEstimate? estimate = await _ai.EstimatePer100gAsync(name, ct);
        if (estimate is null)
            return null;

        return new FoodEstimateOutput(
            estimate.Name,
            estimate.KcalPer100g,
            estimate.ProteinPer100g,
            estimate.CarbsPer100g,
            estimate.FatsPer100g);
    }

    public async Task<FoodUpdateResult> UpdateAsync(Guid foodId, UpdateFoodInput input, CancellationToken ct = default)
    {
        FoodReference? food = await _foods.GetByIdAsync(foodId, ct);
        if (food is null)
            return new FoodUpdateResult(null, false);

        string name = input.CanonicalName.Trim();
        string normalized = TextNormalizer.Normalize(name);
        if (await NameConflictsAsync(food.Id, normalized, ct))
            return new FoodUpdateResult(null, true);

        string previous = TextNormalizer.Normalize(food.CanonicalName);
        food.CanonicalName = name;
        food.KcalPer100g = input.KcalPer100g;
        food.ProteinPer100g = input.ProteinPer100g;
        food.CarbsPer100g = input.CarbsPer100g;
        food.FatsPer100g = input.FatsPer100g;

        if (!string.Equals(previous, normalized, StringComparison.Ordinal) && normalized.Length > 0)
        {
            FoodAlias? principal = food.Aliases.FirstOrDefault(alias => alias.AliasNormalized == previous);
            if (principal is null)
            {
                _foods.AddFoodAlias(new FoodAlias
                {
                    FoodReferenceId = food.Id,
                    AliasNormalized = normalized
                });
            }
            else
            {
                principal.AliasNormalized = normalized;
            }
        }

        await _foods.SaveChangesAsync(ct);
        return new FoodUpdateResult(ToOutput(food), false);
    }

    public async Task<bool> DeleteAsync(Guid foodId, CancellationToken ct = default)
    {
        FoodReference? food = await _foods.GetByIdAsync(foodId, ct);
        if (food is null)
            return false;

        _foods.RemoveFoodReference(food);
        await _foods.SaveChangesAsync(ct);
        return true;
    }

    private async Task<bool> NameConflictsAsync(Guid foodId, string normalized, CancellationToken ct)
    {
        if (normalized.Length == 0)
            return false;

        if (await _foods.AliasUsedByOtherAsync(foodId, normalized, ct))
            return true;

        List<string> names = await _foods.ListOtherCanonicalNamesAsync(foodId, ct);
        return names.Any(name => TextNormalizer.Normalize(name) == normalized);
    }

    private static FoodReferenceOutput ToOutput(FoodReference food)
        => new(food.Id, food.CanonicalName, food.KcalPer100g, food.ProteinPer100g, food.CarbsPer100g, food.FatsPer100g);
}
