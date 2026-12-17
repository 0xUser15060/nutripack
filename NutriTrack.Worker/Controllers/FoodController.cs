using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;

namespace NutriTrack.Worker.Controllers;

[ApiController]
[Route("api/foods")]
public sealed class FoodController : ControllerBase
{
    private readonly IFoodService _foods;
    private readonly IValidator<UpdateFoodInput> _updateValidator;

    public FoodController(IFoodService foods, IValidator<UpdateFoodInput> updateValidator)
    {
        _foods = foods;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? q, CancellationToken ct)
    {
        List<FoodReferenceOutput> foods = await _foods.SearchAsync(q, ct);
        return Ok(foods);
    }

    [HttpPost("estimate")]
    public async Task<IActionResult> Estimate(EstimateFoodInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            return BadRequest(new AppError(AppErrorCode.Validation, "Food name is required."));

        FoodEstimateOutput? estimate = await _foods.EstimateAsync(input.Name, ct);
        if (estimate is null)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new AppError(AppErrorCode.AiUnavailable, "AI food estimate is unavailable."));
        }

        return Ok(estimate);
    }

    [HttpPut("{foodId:guid}")]
    public async Task<IActionResult> Update(Guid foodId, UpdateFoodInput input, CancellationToken ct)
    {
        FluentValidation.Results.ValidationResult result = await _updateValidator.ValidateAsync(input, ct);
        if (!result.IsValid)
        {
            string message = string.Join(" ", result.Errors.Select(error => error.ErrorMessage));
            return BadRequest(new AppError(AppErrorCode.Validation, message));
        }

        FoodUpdateResult updated = await _foods.UpdateAsync(foodId, input, ct);
        if (updated.Conflict)
            return Conflict(new AppError(AppErrorCode.Conflict, "Food name is already used."));
        if (updated.Food is null)
            return NotFound(new AppError(AppErrorCode.NotFound, "Food not found."));

        return Ok(updated.Food);
    }

    [HttpDelete("{foodId:guid}")]
    public async Task<IActionResult> Delete(Guid foodId, CancellationToken ct)
    {
        bool deleted = await _foods.DeleteAsync(foodId, ct);
        if (!deleted)
            return NotFound(new AppError(AppErrorCode.NotFound, "Food not found."));

        return NoContent();
    }
}
