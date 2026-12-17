using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;

namespace NutriTrack.Worker.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly IValidator<RegisterInput> _registerValidator;
    private readonly IValidator<LoginInput> _loginValidator;

    public AuthController(
        IAuthService auth,
        IValidator<RegisterInput> registerValidator,
        IValidator<LoginInput> loginValidator)
    {
        _auth = auth;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterInput input, CancellationToken ct)
    {
        IActionResult? invalid = await InvalidAsync(_registerValidator, input, ct);
        if (invalid is not null)
            return invalid;

        AuthOutput? created = await _auth.RegisterAsync(input, ct);
        if (created is null)
            return Conflict(new AppError(AppErrorCode.Conflict, "Username or email is already taken."));

        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginInput input, CancellationToken ct)
    {
        IActionResult? invalid = await InvalidAsync(_loginValidator, input, ct);
        if (invalid is not null)
            return invalid;

        AuthOutput? signedIn = await _auth.LoginAsync(input, ct);
        if (signedIn is null)
            return BadRequest(new AppError(AppErrorCode.Validation, "Invalid email or password."));

        return Ok(signedIn);
    }

    private static async Task<IActionResult?> InvalidAsync<T>(
        IValidator<T> validator,
        T input,
        CancellationToken ct)
    {
        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(input, ct);
        if (result.IsValid)
            return null;

        string message = string.Join(" ", result.Errors.Select(error => error.ErrorMessage));
        return new BadRequestObjectResult(new AppError(AppErrorCode.Validation, message));
    }
}
