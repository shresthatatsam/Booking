using Booking.Api.DTOs;
using Booking.Api.DTOs.RequestDtos.CLub;
using Booking.Api.DTOs.ResponseDtos.CLub;
using Booking.Api.Interfaces;
using EverestRemit.Api.DTOs;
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


    [Authorize(Roles = "SuperAdminOnly")]
    [HttpPut("{clubId}/approve")]
    public async Task<IActionResult> ApproveClub(
    int clubId,
    CancellationToken ct)
    {
        try
        {
            var result = await clubService.ApproveClubAsync(clubId, ct);

            if (!result)
            {
                return NotFound(
                    ApiResponse<object>.Fail("Club not found"));
            }

            return Ok(
                ApiResponse<object>.Ok(
                    new
                    {
                        ClubId = clubId,
                        IsApproved = true
                    },
                    "Club approved successfully"));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(
                ApiResponse<object>.Fail(ex.Message));
        }
    }

    [Authorize(Policy = "SuperAdminOnly")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetUnapprovedClubs(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    CancellationToken ct = default)
    {
        try
        {
            var result = await clubService.GetUnapprovedClubsAsync(
                pageNumber,
                pageSize,
                ct);

            return Ok(
                ApiResponse<PaginatedResponse<ClubResponse>>.Ok(
                    result,
                    "Unapproved clubs retrieved successfully"));
        }
        catch (Exception)
        {
            return StatusCode(
                500,
                ApiResponse<object>.Fail(
                    "An error occurred while retrieving unapproved clubs"));
        }
    }

    [Authorize(Policy = "User,SuperAdminOnly")]
    [HttpGet]
    public async Task<IActionResult> GetApprovedClubs(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    CancellationToken ct = default)
    {
        try
        {
            var result = await clubService.GetApprovedClubsAsync(
                pageNumber,
                pageSize,
                ct);

            return Ok(
                ApiResponse<PaginatedResponse<ClubResponse>>.Ok(
                    result,
                    "Unapproved clubs retrieved successfully"));
        }
        catch (Exception)
        {
            return StatusCode(
                500,
                ApiResponse<object>.Fail(
                    "An error occurred while retrieving unapproved clubs"));
        }
    }

}