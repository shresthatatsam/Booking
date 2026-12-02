using Booking.Api.DTOs;
using Booking.Api.DTOs.RequestDtos;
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
    public async Task<IActionResult> Create(CreateClubRequest request,CancellationToken ct)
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
    public async Task<IActionResult> GetMyClubs(CancellationToken ct)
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


    [Authorize(Roles = "SuperAdmin")]
    [HttpPut("{clubId}/approve")]
    public async Task<IActionResult> ApproveClub(Guid clubId,CancellationToken ct)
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

    [Authorize(Roles = "SuperAdmin")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetUnapprovedClubs([FromQuery] PaginationRequest request,CancellationToken ct)
    {
        try
        {
            var result = await clubService.GetUnapprovedClubsAsync(
                request.PageNumber,
                request.PageSize,
                ct);

            return Ok(
                ApiResponse<PaginatedResponse<ClubResponse>>.Ok(
                    result,
                    "Pending clubs retrieved successfully"));
        }
        catch (Exception)
        {
            return StatusCode(
                500,
                ApiResponse<object>.Fail(
                    "An error occurred while retrieving pending clubs"));
        }
    }

    [Authorize(Roles = "User,SuperAdmin")]
    [HttpGet("Approved")]
    public async Task<IActionResult> GetApprovedClubs([FromQuery] PaginationRequest request,CancellationToken ct)
    {
        try
        {
            var result = await clubService.GetApprovedClubsAsync(
                request.PageNumber,
                request.PageSize,
                ct);

            return Ok(
                ApiResponse<PaginatedResponse<ClubResponse>>.Ok(
                    result,
                    "Approved clubs retrieved successfully"));
        }
        catch (Exception)
        {
            return StatusCode(
                500,
                ApiResponse<object>.Fail(
                    "An error occurred while retrieving approved clubs"));
        }
    }

}