using NutriTrack.Shared.Enums;

namespace NutriTrack.Shared.Dtos;

public record AddMealInput(
    string RawText,
    DateTime? EatenAtUtc = null
);

public record DeleteMealInput(
    Guid MealID
);

public record UpdateMealItemInput(
    string DisplayName,
    double Quantity,
    string Unit,
    double Grams,
    int Kcal,
    double ProteinGrams,
    double CarbsGrams,
    double FatsGrams
);

public record MealItemOutput(
    Guid ID,
    Guid? FoodReferenceID,
    string DisplayName,
    double Quantity,
    string Unit,
    double Grams,
    int Kcal,
    double ProteinGrams,
    double CarbsGrams,
    double FatsGrams,
    bool NeedsReview
);

public record MealOutput(
    Guid ID,
    string RawText,
    DateTime EatenAtUtc,
    FoodDataSource Source,
    int TotalKcal,
    double TotalProteinGrams,
    double TotalCarbsGrams,
    double TotalFatsGrams,
    List<MealItemOutput> Items
);