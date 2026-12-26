using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Errors;
using NutriTrack.Worker.Services.IServices;

namespace NutriTrack.Worker.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly IValidator<RegisterInput> _registerValidator;
    private readonly IValidator<LoginInput> _loginValidator;

    public AuthController(IAuthService auth, IValidator<RegisterInput> registerValidator, IValidator<LoginInput> loginValidator)
    {
        _auth = auth;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthOutput>> Register(RegisterInput input, CancellationToken ct)
    {
        await _registerValidator.ValidateOrThrowAsync(input, ct);

        AuthOutput created = await _auth.RegisterAsync(input, ct);

        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthOutput>> Login(LoginInput input, CancellationToken ct)
    {
        await _loginValidator.ValidateOrThrowAsync(input, ct);

        AuthOutput signedIn = await _auth.LoginAsync(input, ct);

        return Ok(signedIn);
    }
}
