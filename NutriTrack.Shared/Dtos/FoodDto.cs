namespace NutriTrack.Shared.Dtos;

public record FoodReferenceOutput(
    Guid ID,
    string CanonicalName,
    double KcalPer100g,
    double ProteinPer100g,
    double CarbsPer100g,
    double FatsPer100g
);

public record UpdateFoodInput(
    string CanonicalName,
    double KcalPer100g,
    double ProteinPer100g,
    double CarbsPer100g,
    double FatsPer100g
);

public record EstimateFoodInput(
    string Name
);

public record FoodEstimateOutput(
    string Name,
    double KcalPer100g,
    double ProteinPer100g,
    double CarbsPer100g,
    double FatsPer100g
);
