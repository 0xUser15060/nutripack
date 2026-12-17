using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;

namespace NutriTrack.Worker.Controllers;

[ApiController]
public sealed class AlertController : ControllerBase
{
    private readonly IAlertService _alerts;
    private readonly IValidator<MarkAlertReadInput> _validator;

    public AlertController(IAlertService alerts, IValidator<MarkAlertReadInput> validator)
    {
        _alerts = alerts;
        _validator = validator;
    }

    [HttpPost("api/alerts/{userId:guid}/{alertId:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid userId, Guid alertId, CancellationToken ct)
    {
        FluentValidation.Results.ValidationResult result = await _validator.ValidateAsync(new MarkAlertReadInput(alertId), ct);
        if (!result.IsValid)
        {
            string message = string.Join(" ", result.Errors.Select(error => error.ErrorMessage));
            return BadRequest(new AppError(AppErrorCode.Validation, message));
        }

        bool updated = await _alerts.MarkAlertAsReadAsync(userId, alertId, ct);
        if (!updated)
            return NotFound(new AppError(AppErrorCode.NotFound, "Alert not found."));

        return NoContent();
    }
}
