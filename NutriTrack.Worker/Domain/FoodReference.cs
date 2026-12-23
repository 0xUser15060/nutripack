namespace NutriTrack.Worker.Domain;

public class FoodReference
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CanonicalName { get; set; } = string.Empty;

    public decimal KcalPer100g { get; set; }
    public decimal ProteinPer100g { get; set; }
    public decimal CarbsPer100g { get; set; }
    public decimal FatsPer100g { get; set; }
}
