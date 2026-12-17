using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NutriTrack.Shared.Enums;
using NutriTrack.Worker.Domain;
using NutriTrack.Worker.Options;
using NutriTrack.Worker.Utils;
using Xunit;

namespace NutriTrack.Tests;

public sealed class CoreUtilsTests
{
    [Fact]
    public void MetabolicCalculator_MatchesReferenceSeedCase()
    {
        MetabolicResult result = MetabolicCalculator.Calculate(
            sex: BiologicalSex.Male,
            age: 20,
            weightKg: 82.0,
            heightCm: 172.0,
            activityLevel: ActivityLevel.Moderate,
            goalType: GoalType.Lose);

        Assert.Equal(1800, result.Bmr);
        Assert.Equal(2790, result.Tdee);
        Assert.Equal(2290, result.TargetKcal);
        Assert.Equal(164.0, result.TargetProteinGrams);
        Assert.Equal(65.6, result.TargetFatsGrams);
        Assert.Equal(260.9, result.TargetCarbsGrams);
    }

    [Fact]
    public void WorkoutEnergy_UsesMetTimesWeightTimesHours()
    {
        int kcal = WorkoutEnergy.CalculateKcal(met: 8, weightKg: 82, durationMin: 30);

        Assert.Equal(328, kcal);
    }

    [Fact]
    public void TextNormalizer_FoldsCaseSpacesAndAccents()
    {
        Assert.Equal("chicken breast", TextNormalizer.Normalize("  Chicken   Breast "));
        Assert.Equal("chicken breast", TextNormalizer.Normalize("CHICKEN BREAST"));
        Assert.Equal("creme", TextNormalizer.Normalize("Crème"));
        Assert.Equal(string.Empty, TextNormalizer.Normalize("   "));
    }

    [Fact]
    public void Clock_MapsUtcToParisCivilDate()
    {
        DateTime winterLateUtc = new(2026, 1, 15, 23, 30, 0, DateTimeKind.Utc);
        DateTime summerEveningUtc = new(2026, 7, 15, 21, 30, 0, DateTimeKind.Utc);

        Assert.Equal(new DateOnly(2026, 1, 16), Clock.ToLocalDate(winterLateUtc, "Europe/Paris"));
        Assert.Equal(new DateOnly(2026, 7, 15), Clock.ToLocalDate(summerEveningUtc, "Europe/Paris"));
    }

    [Fact]
    public void PasswordHasher_HashesAndVerifies()
    {
        var hasher = new PasswordHasher();
        var user = new User { Email = "alex@nutritrack.local", Username = "alex" };

        user.PasswordHash = hasher.Hash(user, "Alex1234!");

        Assert.StartsWith("AQAAAA", user.PasswordHash);
        Assert.True(hasher.Verify(user, "Alex1234!"));
        Assert.False(hasher.Verify(user, "WrongPassword"));
    }

    [Fact]
    public async Task AiNutritionClient_ReturnsNullWhenKeyIsMissing()
    {
        var options = Options.Create(new AiOptions
        {
            Provider = "openai",
            Model = "gpt-4o-mini",
            BaseUrl = "https://api.openai.com/v1",
            ApiKey = "",
            TimeoutSeconds = 15
        });

        var client = new AiNutritionClient(new HttpClient(), options, NullLogger<AiNutritionClient>.Instance);

        AiFoodEstimate? estimate = await client.EstimatePer100gAsync("chicken breast");

        Assert.Null(estimate);
    }
}
