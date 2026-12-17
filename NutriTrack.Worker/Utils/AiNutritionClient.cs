using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NutriTrack.Worker.Options;

namespace NutriTrack.Worker.Utils;

public sealed record AiFoodEstimate(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("kcalPer100g")] double KcalPer100g,
    [property: JsonPropertyName("proteinPer100g")] double ProteinPer100g,
    [property: JsonPropertyName("carbsPer100g")] double CarbsPer100g,
    [property: JsonPropertyName("fatsPer100g")] double FatsPer100g
);

public sealed class AiNutritionClient
{
    private readonly HttpClient _http;
    private readonly AiOptions _options;
    private readonly ILogger<AiNutritionClient> _logger;

    public AiNutritionClient(
        HttpClient http,
        IOptions<AiOptions> options,
        ILogger<AiNutritionClient> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<AiFoodEstimate?> EstimatePer100gAsync(string foodName, CancellationToken ct = default)
    {
        if (!_options.IsConfigured || string.IsNullOrWhiteSpace(foodName))
            return null;

        try
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{_options.BaseUrl.TrimEnd('/')}/chat/completions");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);

            var body = new
            {
                model = _options.Model,
                temperature = 0.1,
                response_format = new { type = "json_object" },
                messages = new object[]
                {
                    new
                    {
                        role = "system",
                        content = """
                        You estimate nutrition for one food the user typed in English.
                        Correct obvious typos and return one short canonical name, as served.
                        Values are per 100g. Do not choose a portion and do not add extra foods.

                        Examples:
                        - "chiccken" -> "Chicken breast"
                        - "white rice" -> "Cooked white rice"
                        - "bananna" -> "Banana"
                        - "olive oil" -> "Olive oil"

                        Respond ONLY with valid JSON:
                        {"name":"string","kcalPer100g":number,"proteinPer100g":number,"carbsPer100g":number,"fatsPer100g":number}
                        """
                    },
                    new { role = "user", content = foodName.Trim() }
                }
            };

            request.Content = JsonContent.Create(body);

            using HttpResponseMessage response = await _http.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("AiNutritionClient HTTP {StatusCode}", (int)response.StatusCode);
                return null;
            }

            using JsonDocument doc = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(ct),
                cancellationToken: ct);

            string? content = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrWhiteSpace(content))
                return null;

            AiFoodEstimate? estimate = JsonSerializer.Deserialize<AiFoodEstimate>(StripFences(content));
            if (estimate is null || string.IsNullOrWhiteSpace(estimate.Name))
                return null;

            if (estimate.KcalPer100g < 0
                || estimate.ProteinPer100g < 0
                || estimate.CarbsPer100g < 0
                || estimate.FatsPer100g < 0)
                return null;

            return estimate;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "AI food estimate failed for {FoodName}", foodName);
            return null;
        }
    }

    private static string StripFences(string content)
    {
        string trimmed = content.Trim();
        if (!trimmed.StartsWith("```", StringComparison.Ordinal))
            return trimmed;

        int firstNewline = trimmed.IndexOf('\n');
        int lastFence = trimmed.LastIndexOf("```", StringComparison.Ordinal);
        if (firstNewline < 0 || lastFence <= firstNewline)
            return trimmed;

        return trimmed[(firstNewline + 1)..lastFence].Trim();
    }
}
