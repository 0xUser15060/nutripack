using Microsoft.AspNetCore.Mvc;
using NutriTrack.Shared.Dtos;
using NutriTrack.Worker.Abstractions;

namespace NutriTrack.Worker.Controllers;

[ApiController]
public sealed class DayController : ControllerBase
{
    private readonly IJournalService _journal;

    public DayController(IJournalService journal) => _journal = journal;

    [HttpGet("api/days/{userId:guid}")]
    public async Task<IActionResult> Get(Guid userId, [FromQuery] DateOnly? date, CancellationToken ct)
    {
        DailySummaryOutput? summary = await _journal.GetDailySummaryAsync(userId, date, ct);
        if (summary is null)
            return NotFound(new AppError(AppErrorCode.NotFound, "User not found."));

        return Ok(summary);
    }
}
