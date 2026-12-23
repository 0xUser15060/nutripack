using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace NutriTrack.Worker.Data;

public sealed class DecimalToRealConverter : ValueConverter<decimal, double>
{
    public DecimalToRealConverter() : base(value => (double)value, value => (decimal)value)
    {}
}

public sealed class UtcDateTimeConverter : ValueConverter<DateTime, string>
{
    public UtcDateTimeConverter() : base(value => Write(value), text => Read(text))
    {}

    private static string Write(DateTime value)
    {
        if (value.Kind == DateTimeKind.Unspecified)
            throw new InvalidOperationException(
                "DateTime with Kind=Unspecified cannot be stored. Use a UTC or Local value.");

        return value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
    }

    private static DateTime Read(string text)
        => DateTime.ParseExact(text, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
}

public sealed class SnakeCaseEnumConverter<TEnum> : ValueConverter<TEnum, string> where TEnum : struct, Enum
{
    private static readonly Dictionary<TEnum, string> Names = Enum.GetValues<TEnum>()
        .ToDictionary(value => value, value => JsonNamingPolicy.SnakeCaseLower.ConvertName(value.ToString()));

    private static readonly Dictionary<string, TEnum> Values = Names
        .ToDictionary(pair => pair.Value, pair => pair.Key, StringComparer.Ordinal);

    public SnakeCaseEnumConverter() : base(value => Write(value), text => Read(text))
    {}

    private static string Write(TEnum value)
        => Names.TryGetValue(value, out string? name)
            ? name
            : throw new InvalidOperationException($"Unknown {typeof(TEnum).Name} value: {value}.");

    private static TEnum Read(string text)
        => Values.TryGetValue(text, out TEnum value)
            ? value
            : throw new InvalidOperationException($"Unknown {typeof(TEnum).Name} text in database: '{text}'.");
}
