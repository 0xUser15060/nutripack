using FluentValidation;
using NutriTrack.Shared.Dtos;
using NutriTrack.Shared.Enums;

namespace NutriTrack.Shared.Validators;

public sealed class AddMealInputValidator : AbstractValidator<AddMealInput>
{
    public AddMealInputValidator()
    {
        RuleFor(x => x.EatenAtUtc)
            .LessThanOrEqualTo(_ => DateTime.UtcNow.AddMinutes(5))
            .When(x => x.EatenAtUtc.HasValue)
            .WithMessage("Meal time cannot be in the future.");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Add at least one food.")
            .Must(items => items.Count <= 20).WithMessage("A meal can contain at most 20 foods.");

        RuleForEach(x => x.Items).SetValidator(new AddMealItemInputValidator());
    }
}

public sealed class AddMealItemInputValidator : AbstractValidator<AddMealItemInput>
{
    public AddMealItemInputValidator()
    {
        RuleFor(x => x.Grams)
            .GreaterThan(0).WithMessage("Grams must be greater than 0.")
            .LessThanOrEqualTo(2000).WithMessage("Grams must be at most 2000.");

        When(x => x.FoodReferenceID.HasValue, () =>
        {
            RuleFor(x => x.FoodReferenceID)
                .NotEmpty().WithMessage("Food id is required.");

            RuleFor(x => x.Source)
                .Equal(FoodDataSource.Local)
                .WithMessage("A catalog food uses the local source.");
        });

        When(x => x.FoodReferenceID is null, () =>
        {
            RuleFor(x => x.DisplayName)
                .NotEmpty().WithMessage("Food name is required.")
                .MaximumLength(100).WithMessage("Food name must be at most 100 characters.");

            RuleFor(x => x.KcalPer100g)
                .NotNull().WithMessage("Calories per 100 g are required.")
                .InclusiveBetween(0, 1000).WithMessage("Calories per 100 g must be between 0 and 1000.");

            RuleFor(x => x.ProteinPer100g)
                .NotNull().WithMessage("Protein per 100 g is required.")
                .InclusiveBetween(0, 100).WithMessage("Protein per 100 g must be between 0 and 100 g.");

            RuleFor(x => x.CarbsPer100g)
                .NotNull().WithMessage("Carbs per 100 g are required.")
                .InclusiveBetween(0, 100).WithMessage("Carbs per 100 g must be between 0 and 100 g.");

            RuleFor(x => x.FatsPer100g)
                .NotNull().WithMessage("Fats per 100 g are required.")
                .InclusiveBetween(0, 100).WithMessage("Fats per 100 g must be between 0 and 100 g.");

            RuleFor(x => x.Source)
                .Must(source => source is FoodDataSource.Manual or FoodDataSource.Ai)
                .WithMessage("A new food is entered manually or by the AI.");
        });
    }
}

public sealed class UpdateMealItemInputValidator : AbstractValidator<UpdateMealItemInput>
{
    public UpdateMealItemInputValidator()
    {
        RuleFor(x => x.Grams)
            .GreaterThan(0).WithMessage("Grams must be greater than 0.")
            .LessThanOrEqualTo(2000).WithMessage("Grams must be at most 2000.");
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
