namespace NutriTrack.Worker.Domain;

public class ActivityCatalog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public decimal Met { get; set; }
}
