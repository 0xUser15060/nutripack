using FluentValidation;
using NutriTrack.Shared.Dtos;

namespace NutriTrack.Shared.Validators;

public sealed class UpdateProfileInputValidator : AbstractValidator<UpdateProfileInput>
{
    public UpdateProfileInputValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Display name is required.")
            .MaximumLength(60).WithMessage("Display name must be at most 60 characters.");

        RuleFor(x => x.Sex)
            .IsInEnum().WithMessage("Biological sex is invalid.");

        RuleFor(x => x.BirthDate)
            .Must(date => date > new DateOnly(1900, 1, 1) && date < DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Birth date must be after 1900 and before today.");

        RuleFor(x => x.WeightKg)
            .InclusiveBetween(30, 350)
            .WithMessage("Weight must be between 30 and 350 kg.");

        RuleFor(x => x.HeightCm)
            .InclusiveBetween(100, 250)
            .WithMessage("Height must be between 100 and 250 cm.");

        RuleFor(x => x.ActivityLevel)
            .IsInEnum().WithMessage("Activity level is invalid.");

        RuleFor(x => x.GoalType)
            .IsInEnum().WithMessage("Goal type is invalid.");

        RuleFor(x => x.TargetWeightKg)
            .InclusiveBetween(30, 350)
            .WithMessage("Target weight must be between 30 and 350 kg.");
    }
}
