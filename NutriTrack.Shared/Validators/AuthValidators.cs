using FluentValidation;
using NutriTrack.Shared.Dtos;

namespace NutriTrack.Shared.Validators;

public sealed class RegisterInputValidator : AbstractValidator<RegisterInput>
{
    private const int MinimumAge = 13;
    private const int MaximumAge = 120;

    public RegisterInputValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters.")
            .MaximumLength(30).WithMessage("Username must be at most 30 characters.")
            .Matches("^[a-zA-Z0-9_-]+$").WithMessage("Username can only contain letters, digits, _ and -.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email format is invalid.")
            .MaximumLength(150).WithMessage("Email must be at most 150 characters.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
            .MaximumLength(128).WithMessage("Password must be at most 128 characters.");

        RuleFor(x => x.Sex)
            .IsInEnum().WithMessage("Sex must be male or female.");

        RuleFor(x => x.BirthDate)
            .Must(HaveAllowedAge)
            .WithMessage($"Age must be between {MinimumAge} and {MaximumAge} years.");
    }

    private static bool HaveAllowedAge(DateOnly birthDate)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        return birthDate <= today.AddYears(-MinimumAge)        
            && birthDate > today.AddYears(-(MaximumAge + 1));  
    }
}

public sealed class LoginInputValidator : AbstractValidator<LoginInput>
{
    public LoginInputValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email format is invalid.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.");
    }
}
