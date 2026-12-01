using Booking.Api.DTOs;
using Booking.Api.DTOs.RequestDtos.CLub;
using Booking.Api.DTOs.ResponseDtos.CLub;
using Booking.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Booking.Api.Controllers;

[ApiController]
[Route("api/clubs")]
public class ClubController(IClubService clubService) : ControllerBase
{
    // CREATE CLUB
    [HttpPost]
    [Authorize(Roles = "ClubAdmin,SuperAdmin")]
    public async Task<IActionResult> Create(
        CreateClubRequest request,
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
            var club = await clubService.CreateAsync(
                userId,
                request,
                ct);

            return StatusCode(
                201,
                ApiResponse<ClubResponse>.Ok(
                    club,
                    "Club created successfully"));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(
                ApiResponse<object>.Fail(ex.Message));
        }
    }

    // GET MY CLUBS
    [HttpGet("my")]
    [Authorize(Roles = "ClubAdmin,SuperAdmin")]
    public async Task<IActionResult> GetMyClubs(
        CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(
                ApiResponse<object>.Fail("Unauthorized"));
        }

        var clubs = await clubService.GetMyClubsAsync(
            userId,
            ct);

        return Ok(
            ApiResponse<IReadOnlyList<ClubResponse>>.Ok(
                clubs,
                "Clubs retrieved successfully"));
    }
}