using FluentValidation;
using NutriTrack.Shared.Dtos;

namespace NutriTrack.Shared.Validators;

public sealed class AddWorkoutInputValidator : AbstractValidator<AddWorkoutInput>
{
    public AddWorkoutInputValidator()
    {
        RuleFor(x => x.ActivityCode)
            .NotEmpty().WithMessage("Activity code is required.")
            .MaximumLength(50).WithMessage("Activity code must be at most 50 characters.");

        RuleFor(x => x.CustomLabel)
            .MaximumLength(100).WithMessage("Custom label must be at most 100 characters.")
            .When(x => x.CustomLabel is not null);

        RuleFor(x => x.StartedAtUtc)
            .LessThanOrEqualTo(_ => DateTime.UtcNow.AddMinutes(5))
            .When(x => x.StartedAtUtc.HasValue)
            .WithMessage("Workout start time cannot be in the future.");

        RuleFor(x => x.DurationMin)
            .InclusiveBetween(1, 720)
            .WithMessage("Duration must be between 1 and 720 minutes.");
    }
}

public sealed class DeleteWorkoutInputValidator : AbstractValidator<DeleteWorkoutInput>
{
    public DeleteWorkoutInputValidator()
    {
        RuleFor(x => x.WorkoutID)
            .NotEmpty().WithMessage("Workout id is required.");
    }
}
