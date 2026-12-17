using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;

namespace NutriTrack.Worker.Controllers;

[ApiController]
[Route("api/profile")]
public sealed class ProfileController : ControllerBase
{
    private readonly IProfileService _profile;
    private readonly IValidator<UpdateProfileInput> _validator;

    public ProfileController(IProfileService profile, IValidator<UpdateProfileInput> validator)
    {
        _profile = profile;
        _validator = validator;
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> Get(Guid userId, CancellationToken ct)
    {
        try
        {
            ProfileOutput? profile = await _profile.GetProfileAsync(userId, ct);
            return Ok(profile);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new AppError(AppErrorCode.NotFound, "User not found."));
        }
    }

    [HttpPut("{userId:guid}")]
    public async Task<IActionResult> Update(Guid userId, UpdateProfileInput input, CancellationToken ct)
    {
        FluentValidation.Results.ValidationResult result = await _validator.ValidateAsync(input, ct);
        if (!result.IsValid)
        {
            string message = string.Join(" ", result.Errors.Select(error => error.ErrorMessage));
            return BadRequest(new AppError(AppErrorCode.Validation, message));
        }

        try
        {
            ProfileOutput profile = await _profile.UpdateProfileAsync(userId, input, ct);
            return Ok(profile);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new AppError(AppErrorCode.NotFound, "User not found."));
        }
    }
}
