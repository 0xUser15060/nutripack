namespace NutriTrack.Worker.Utils;

public static class WorkoutEnergy
{
    public static int CalculateKcal(double met, double weightKg, int durationMin)
    {
        double hours = durationMin / 60.0;
        return (int)Math.Round(met * weightKg * hours, MidpointRounding.AwayFromZero);
    }
}
