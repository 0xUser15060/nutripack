using FluentValidation;
using NutriTrack.Shared.Dtos;

namespace NutriTrack.Shared.Validators;

public sealed class AddMealInputValidator : AbstractValidator<AddMealInput>
{
    public AddMealInputValidator()
    {
        RuleFor(x => x.RawText)
            .NotEmpty().WithMessage("Describe at least one food.")
            .MinimumLength(2).WithMessage("Meal text must be at least 2 characters.")
            .MaximumLength(500).WithMessage("Meal text must be at most 500 characters.");

        RuleFor(x => x.EatenAtUtc)
            .LessThanOrEqualTo(_ => DateTime.UtcNow.AddMinutes(5))
            .When(x => x.EatenAtUtc.HasValue)
            .WithMessage("Meal time cannot be in the future.");
    }
}

public sealed class UpdateMealItemInputValidator : AbstractValidator<UpdateMealItemInput>
{
    public UpdateMealItemInputValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Food name is required.")
            .MaximumLength(100).WithMessage("Food name must be at most 100 characters.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0.");

        RuleFor(x => x.Unit)
            .NotEmpty().WithMessage("Unit is required.")
            .MaximumLength(20).WithMessage("Unit must be at most 20 characters.");

        RuleFor(x => x.Grams)
            .GreaterThan(0).WithMessage("Grams must be greater than 0.");

        RuleFor(x => x.Kcal)
            .InclusiveBetween(0, 10000)
            .WithMessage("Calories must be between 0 and 10000.");

        RuleFor(x => x.ProteinGrams)
            .InclusiveBetween(0, 1000)
            .WithMessage("Protein must be between 0 and 1000 g.");

        RuleFor(x => x.CarbsGrams)
            .InclusiveBetween(0, 1000)
            .WithMessage("Carbs must be between 0 and 1000 g.");

        RuleFor(x => x.FatsGrams)
            .InclusiveBetween(0, 1000)
            .WithMessage("Fats must be between 0 and 1000 g.");
    }
}

public sealed class DeleteMealInputValidator : AbstractValidator<DeleteMealInput>
{
    public DeleteMealInputValidator()
    {
        RuleFor(x => x.MealID)
            .NotEmpty().WithMessage("Meal id is required.");
    }
}
