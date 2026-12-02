using Booking.Api.DTOs;
using Booking.Api.DTOs.RequestDtos.Booking;
using Booking.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Booking.Api.Controllers
{
    [ApiController]
    [Route("api/BookingCourt")]
    public class BookingCourtController(IBookingCourtService bookingService): ControllerBase
    {
        // CREATE BOOKING
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateBookingCourtRequest request,
            CancellationToken ct)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                var result = await bookingService.CreateAsync(
                    userId, request, ct);

                return StatusCode(201,
                    ApiResponse<object>.Ok(
                        result, "Booking created successfully."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<object>.Fail(ex.Message));
            }
        }

        // GET MY BOOKINGS
        [HttpGet("my")]
        public async Task<IActionResult> GetMyBookings(
            CancellationToken ct)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await bookingService.GetMyBookingsAsync(
                userId, ct);

            return Ok(ApiResponse<object>.Ok(
                result, "Bookings retrieved successfully."));
        }

        // GET BOOKING BY ID
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken ct)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await bookingService.GetByIdAsync(
                id, userId, ct);

            if (result == null)
                return NotFound(
                    ApiResponse<object>.Fail("Booking not found."));

            return Ok(ApiResponse<object>.Ok(
                result, "Booking retrieved successfully."));
        }

        // CANCEL BOOKING
        [HttpPatch("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(
            Guid id,
            CancellationToken ct)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                await bookingService.CancelAsync(id, userId, ct);

                return Ok(ApiResponse<object>.Ok(
                    new { },
                    "Booking cancelled successfully."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<object>.Fail(ex.Message));
            }
        }
    }
}
