using Microsoft.EntityFrameworkCore;
using NutriTrack.Worker.Data;

namespace NutriTrack.Worker.Repositories;

internal static class RepositoryHelpers
{
    private static readonly UtcDateTimeConverter UtcConverter = new();

    public static void RequireUtc(params ReadOnlySpan<DateTime> bounds)
    {
        foreach (DateTime bound in bounds)
        {
            if (bound.Kind == DateTimeKind.Unspecified)
                throw new ArgumentException("DateTime bounds must be UTC, not Unspecified.");
        }
    }

    public static string Normalize(string text) => text.Trim().ToLowerInvariant();

    public static string ToSql(DateTime value) => (string)UtcConverter.ConvertToProvider(value)!;

    public static string ToSql<TEnum>(TEnum value) where TEnum : struct, Enum
        => (string)new SnakeCaseEnumConverter<TEnum>().ConvertToProvider(value)!;

    
    public static async Task InsertAsync(this AppDbContext db, IReadOnlyCollection<object> entities, CancellationToken ct)
    {
        try
        {
            db.AddRange(entities);
            await db.SaveChangesAsync(ct);
        }
        finally
        {
            foreach (object entity in entities)
                db.Entry(entity).State = EntityState.Detached;
        }
    }
}
