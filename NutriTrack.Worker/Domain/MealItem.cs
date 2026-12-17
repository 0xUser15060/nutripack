using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Domain;

public class MealItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MealId { get; set; }
    public Guid? FoodReferenceId { get; set; }

    public string DisplayName { get; set; } = string.Empty;
    public double Grams { get; set; }

    public int Kcal { get; set; }
    public double ProteinGrams { get; set; }
    public double CarbsGrams { get; set; }
    public double FatsGrams { get; set; }

    public FoodDataSource Source { get; set; } = FoodDataSource.Local;

    public Meal? Meal { get; set; }
    public FoodReference? FoodReference { get; set; }
}
