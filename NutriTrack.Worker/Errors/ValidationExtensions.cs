using FluentValidation;
using FluentValidation.Results;
using NutriTrack.Shared.Enums;

namespace NutriTrack.Worker.Errors;

public static class ValidationExtensions
{
    public static async Task ValidateOrThrowAsync<T>(this IValidator<T> validator, T input, CancellationToken ct = default)
    {
        ValidationResult result = await validator.ValidateAsync(input, ct);
        if (result.IsValid)
            return;

        string message = string.Join(" ", result.Errors.Select(error => error.ErrorMessage));
        
        throw new AppException(AppErrorCode.Validation, message);
    }
}
