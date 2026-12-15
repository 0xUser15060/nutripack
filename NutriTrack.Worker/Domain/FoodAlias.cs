namespace NutriTrack.Worker.Domain;

public class FoodAlias
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FoodReferenceId { get; set; }
    public string AliasNormalized { get; set; } = string.Empty;

    public FoodReference? FoodReference { get; set; }
}
