using Booking.Api.DTOs.RequestDtos.Court;
using Booking.Api.Interfaces;
using Booking.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Booking.Api.Controllers;

[ApiController]
[Route("api/courts")]
public class CourtController(ICourtService courtService) : ControllerBase
{
    // CREATE COURT
    [HttpPost]
    [Authorize(Roles = "ClubAdmin,SuperAdmin")]
    public async Task<IActionResult> Create(
        CreateCourtRequest request,
        CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(
                ApiResponse<object>.Fail("Unauthorized"));
        }

        try
        {
            var court = await courtService.CreateAsync(
                userId,
                request,
                ct);

            return StatusCode(
                201,
                ApiResponse<CourtResponse>.Ok(
                    court,
                    "Court created successfully"));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(
                ApiResponse<object>.Fail(ex.Message));
        }
    }

    // GET ALL COURTS FOR A CLUB
    [HttpGet("club/{clubId:int}")]
    [Authorize(Roles = "ClubAdmin,SuperAdmin")]
    public async Task<IActionResult> GetMyCourts(
        Guid clubId,
        CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(
                ApiResponse<object>.Fail("Unauthorized"));
        }

        var courts = await courtService.GetMyCourtsAsync(
            userId,
            clubId,
            ct);

        return Ok(
            ApiResponse<IReadOnlyList<CourtResponse>>.Ok(
                courts,
                "Courts retrieved successfully"));
    }

    // GET SINGLE COURT
    [HttpGet("{courtId:int}")]
    [Authorize(Roles = "ClubAdmin,SuperAdmin")]
    public async Task<IActionResult> GetById(
        Guid courtId,
        CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(
                ApiResponse<object>.Fail("Unauthorized"));
        }

        var court = await courtService.GetByIdAsync(
            userId,
            courtId,
            ct);

        if (court is null)
        {
            return NotFound(
                ApiResponse<object>.Fail("Court not found"));
        }

        return Ok(
            ApiResponse<CourtResponse>.Ok(
                court,
                "Court retrieved successfully"));
    }
}