using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;

namespace NutriTrack.Worker.Controllers;

[ApiController]
public sealed class MealController : ControllerBase
{
    private readonly IMealService _meals;
    private readonly IValidator<AddMealInput> _addValidator;
    private readonly IValidator<UpdateMealItemInput> _updateValidator;

    public MealController(
        IMealService meals,
        IValidator<AddMealInput> addValidator,
        IValidator<UpdateMealItemInput> updateValidator)
    {
        _meals = meals;
        _addValidator = addValidator;
        _updateValidator = updateValidator;
    }

    [HttpPost("api/meals/{userId:guid}")]
    public async Task<IActionResult> Add(Guid userId, AddMealInput input, CancellationToken ct)
    {
        IActionResult? invalid = await InvalidAsync(_addValidator, input, ct);
        if (invalid is not null)
            return invalid;

        try
        {
            MealOutput meal = await _meals.AddMealAsync(userId, input, ct);
            return StatusCode(StatusCodes.Status201Created, meal);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new AppError(AppErrorCode.NotFound, ex.Message));
        }
    }

    [HttpPut("api/meal-items/{userId:guid}/{itemId:guid}")]
    public async Task<IActionResult> Update(Guid userId, Guid itemId, UpdateMealItemInput input, CancellationToken ct)
    {
        IActionResult? invalid = await InvalidAsync(_updateValidator, input, ct);
        if (invalid is not null)
            return invalid;

        MealItemOutput? item = await _meals.UpdateMealItemAsync(userId, itemId, input, ct);
        if (item is null)
            return NotFound(new AppError(AppErrorCode.NotFound, "Meal item not found."));

        return Ok(item);
    }

    [HttpDelete("api/meal-items/{userId:guid}/{itemId:guid}")]
    public async Task<IActionResult> DeleteItem(Guid userId, Guid itemId, CancellationToken ct)
    {
        bool deleted = await _meals.DeleteMealItemAsync(userId, itemId, ct);
        if (!deleted)
            return NotFound(new AppError(AppErrorCode.NotFound, "Meal item not found."));

        return NoContent();
    }

    [HttpDelete("api/meals/{userId:guid}/{mealId:guid}")]
    public async Task<IActionResult> Delete(Guid userId, Guid mealId, CancellationToken ct)
    {
        bool deleted = await _meals.DeleteMealAsync(userId, mealId, ct);
        if (!deleted)
            return NotFound(new AppError(AppErrorCode.NotFound, "Meal not found."));

        return NoContent();
    }

    private static async Task<IActionResult?> InvalidAsync<T>(IValidator<T> validator, T input, CancellationToken ct)
    {
        FluentValidation.Results.ValidationResult result = await validator.ValidateAsync(input, ct);
        if (result.IsValid)
            return null;

        string message = string.Join(" ", result.Errors.Select(error => error.ErrorMessage));
        return new BadRequestObjectResult(new AppError(AppErrorCode.Validation, message));
    }
}
