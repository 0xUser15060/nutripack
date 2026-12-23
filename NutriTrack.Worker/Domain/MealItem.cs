using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Domain;

public class MealItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MealId { get; set; }
    public Guid? FoodReferenceId { get; set; }

    public string DisplayName { get; set; } = string.Empty;
    public decimal Grams { get; set; }

    public int Kcal { get; set; }
    public decimal ProteinGrams { get; set; }
    public decimal CarbsGrams { get; set; }
    public decimal FatsGrams { get; set; }

    public SourceData Source { get; set; } = SourceData.Local;
}
