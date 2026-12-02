using Booking.Api.DTOs;
using Booking.Api.DTOs.ResponseDtos.Court;
using Booking.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Api.Controllers;

[ApiController]
[Route("api/CourtSchedule")]
public class CourtScheduleController(
    ICourtScheduleService scheduleService) : ControllerBase
{
    [HttpGet("{courtId:guid}/schedule")]
    public async Task<IActionResult> GetDailySchedule(
        Guid courtId,
        [FromQuery] DateOnly? date,
        CancellationToken ct)
    {
        try
        {
            var result = await scheduleService.GetDailyScheduleAsync(
                courtId,
                date,
                ct);

            return Ok(
                ApiResponse<CourtDailyScheduleDto>.Ok(
                    result,
                    "Court schedule retrieved successfully"));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ApiResponse<object>.Fail(ex.Message));
        }
        catch (Exception ex) when (
            ex is ArgumentException ||
            ex is InvalidOperationException)
        {
            return BadRequest(ApiResponse<object>.Fail(ex.Message));
        }
    }
}