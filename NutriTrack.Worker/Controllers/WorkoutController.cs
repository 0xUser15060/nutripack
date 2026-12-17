using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;

namespace NutriTrack.Worker.Controllers;

[ApiController]
public sealed class WorkoutController : ControllerBase
{
    private readonly IWorkoutService _workouts;
    private readonly IValidator<AddWorkoutInput> _validator;

    public WorkoutController(IWorkoutService workouts, IValidator<AddWorkoutInput> validator)
    {
        _workouts = workouts;
        _validator = validator;
    }

    [HttpGet("api/activities")]
    public async Task<IActionResult> Catalog(CancellationToken ct)
    {
        List<ActivityCatalogOutput> activities = await _workouts.GetActivityCatalogAsync(ct);
        return Ok(activities);
    }

    [HttpPost("api/workouts/{userId:guid}")]
    public async Task<IActionResult> Add(Guid userId, AddWorkoutInput input, CancellationToken ct)
    {
        FluentValidation.Results.ValidationResult result = await _validator.ValidateAsync(input, ct);
        if (!result.IsValid)
        {
            string message = string.Join(" ", result.Errors.Select(error => error.ErrorMessage));
            return BadRequest(new AppError(AppErrorCode.Validation, message));
        }

        try
        {
            WorkoutOutput workout = await _workouts.AddWorkoutAsync(userId, input, ct);
            return StatusCode(StatusCodes.Status201Created, workout);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new AppError(AppErrorCode.NotFound, ex.Message));
        }
    }

    [HttpDelete("api/workouts/{userId:guid}/{workoutId:guid}")]
    public async Task<IActionResult> Delete(Guid userId, Guid workoutId, CancellationToken ct)
    {
        bool deleted = await _workouts.DeleteWorkoutAsync(userId, workoutId, ct);
        if (!deleted)
            return NotFound(new AppError(AppErrorCode.NotFound, "Workout not found."));

        return NoContent();
    }
}
