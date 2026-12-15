namespace NutriTrack.Worker.Domain;

public class FoodReference
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CanonicalName { get; set; } = string.Empty;

    public double KcalPer100g { get; set; }
    public double ProteinPer100g { get; set; }
    public double CarbsPer100g { get; set; }
    public double FatsPer100g { get; set; }

    public double? GramsPerPiece { get; set; }
    public double? DensityGPerMl { get; set; }

    public List<FoodAlias> Aliases { get; set; } = new();
}
