using NutriTrack.Shared.Enums;

namespace NutriTrack.Shared.Dtos;

public record AddMealItemInput(
    Guid? FoodReferenceID,
    string? DisplayName,
    double Grams,
    double? KcalPer100g,
    double? ProteinPer100g,
    double? CarbsPer100g,
    double? FatsPer100g,
    FoodDataSource Source
);

public record AddMealInput(
    DateTime? EatenAtUtc,
    List<AddMealItemInput> Items
);

public record DeleteMealInput(
    Guid MealID
);

public record UpdateMealItemInput(
    double Grams
);

public record MealItemOutput(
    Guid ID,
    Guid? FoodReferenceID,
    string DisplayName,
    double Grams,
    int Kcal,
    double ProteinGrams,
    double CarbsGrams,
    double FatsGrams,
    FoodDataSource Source
);

public record MealOutput(
    Guid ID,
    DateTime EatenAtUtc,
    int TotalKcal,
    double TotalProteinGrams,
    double TotalCarbsGrams,
    double TotalFatsGrams,
    List<MealItemOutput> Items
);
