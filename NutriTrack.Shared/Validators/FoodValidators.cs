using FluentValidation;
using NutriTrack.Shared.Dtos;

namespace NutriTrack.Shared.Validators;

public sealed class UpdateFoodInputValidator : AbstractValidator<UpdateFoodInput>
{
    public UpdateFoodInputValidator()
    {
        RuleFor(x => x.CanonicalName)
            .NotEmpty().WithMessage("Food name is required.")
            .MaximumLength(100).WithMessage("Food name must be at most 100 characters.");

        RuleFor(x => x.KcalPer100g)
            .InclusiveBetween(0, 1000)
            .WithMessage("Calories per 100 g must be between 0 and 1000.");

        RuleFor(x => x.ProteinPer100g)
            .InclusiveBetween(0, 100)
            .WithMessage("Protein per 100 g must be between 0 and 100 g.");

        RuleFor(x => x.CarbsPer100g)
            .InclusiveBetween(0, 100)
            .WithMessage("Carbs per 100 g must be between 0 and 100 g.");

        RuleFor(x => x.FatsPer100g)
            .InclusiveBetween(0, 100)
            .WithMessage("Fats per 100 g must be between 0 and 100 g.");
    }
}
