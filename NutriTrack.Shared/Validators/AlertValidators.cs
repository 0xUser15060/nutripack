using FluentValidation;
using NutriTrack.Shared.Dtos;

namespace NutriTrack.Shared.Validators;

public sealed class MarkAlertReadInputValidator : AbstractValidator<MarkAlertReadInput>
{
    public MarkAlertReadInputValidator()
    {
        RuleFor(x => x.AlertID)
            .NotEmpty().WithMessage("Alert id is required.");
    }
}
