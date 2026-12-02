using Booking.Api.Data;
using Booking.Api.DTOs.RequestDtos.Booking;
using Booking.Api.DTOs.ResponseDtos.Booking;
using Booking.Api.Entities;
using Booking.Api.Enum;
using Booking.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Booking.Api.Services
{
    public class BookingCourtService(ApplicationDbContext db) : IBookingCourtService
    {
        public async Task<BookingCourtResponseDto> CreateAsync(
            string userId,
            CreateBookingCourtRequest request,
            CancellationToken ct)
        {
            if (request.StartTime.Kind != DateTimeKind.Utc ||
                request.EndTime.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException(
                    "StartTime and EndTime must be supplied in UTC.");
            }

            if (request.StartTime <= DateTime.UtcNow)
                throw new ArgumentException(
                    "Booking start time must be in the future.");

            if (request.EndTime <= request.StartTime)
                throw new ArgumentException(
                    "End time must be after start time.");

            var court = await db.Courts
                .Include(c => c.Club)
                .FirstOrDefaultAsync(
                    c => c.Id == request.CourtId &&
                         c.IsActive &&
                         c.Club != null &&
                         c.Club.IsActive &&
                         c.Club.IsApproved,
                    ct);

            if (court == null)
                throw new KeyNotFoundException(
                    "Court not found or unavailable.");

            // Ensure requested duration matches the court's slot interval.
            var durationMinutes =
                (request.EndTime - request.StartTime).TotalMinutes;

            if (durationMinutes % court.SlotMinutes != 0)
                throw new ArgumentException(
                    $"Booking duration must be a multiple of {court.SlotMinutes} minutes.");

            // Check for overlapping bookings.
            var hasConflict = await db.BookingCourts.AnyAsync(b =>
                     b.CourtId == request.CourtId &&
                     b.Status == BookingCourtStatus.Confirmed &&
                     request.StartTime < b.EndTime &&
                     request.EndTime > b.StartTime,
                     ct);

            if (hasConflict)
                throw new InvalidOperationException(
                    "This court is already booked for the selected time.");

            // Calculate price on the server.
            var totalHours = (decimal)durationMinutes / 60m;
            var totalPrice = court.PricePerHour * totalHours;

            var booking = new BookingCourt
            {
                CourtId = court.Id,
                UserId = userId,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                TotalPrice = totalPrice,
                Status = BookingCourtStatus.PendingPayment,
                Notes = request.Notes?.Trim()
            };

            db.BookingCourts.Add(booking);
            await db.SaveChangesAsync(ct);

            return MapToDto(booking, court);
        }

        public async Task<List<BookingCourtResponseDto>> GetMyBookingsAsync(
            string userId,
            CancellationToken ct)
        {
            var bookings = await db.BookingCourts
                .AsNoTracking()
                .Include(b => b.Court)
                    .ThenInclude(c => c!.Club)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAtUtc)
                .ToListAsync(ct);

            return bookings.Select(b => MapToDto(b, b.Court!)).ToList();
        }

        public async Task<BookingCourtResponseDto?> GetByIdAsync(
            Guid bookingId,
            string userId,
            CancellationToken ct)
        {
            var booking = await db.BookingCourts
                .AsNoTracking()
                .Include(b => b.Court)
                    .ThenInclude(c => c!.Club)
                .FirstOrDefaultAsync(
                    b => b.Id == bookingId && b.UserId == userId,
                    ct);

            if (booking == null)
                return null;

            return MapToDto(booking, booking.Court!);
        }

        public async Task CancelAsync(
            Guid bookingId,
            string userId,
            CancellationToken ct)
        {
            var booking = await db.BookingCourts
                .FirstOrDefaultAsync(
                    b => b.Id == bookingId && b.UserId == userId,
                    ct);

            if (booking == null)
                throw new KeyNotFoundException("Booking not found.");

            if (booking.Status == BookingCourtStatus.Cancelled)
                throw new InvalidOperationException(
                    "Booking is already cancelled.");

            if (booking.Status == BookingCourtStatus.Completed ||
                booking.Status == BookingCourtStatus.Expired)
                throw new InvalidOperationException(
                    "This booking cannot be cancelled.");

            booking.Status = BookingCourtStatus.Cancelled;
            booking.CancelledAtUtc = DateTime.UtcNow;
            booking.UpdatedAtUtc = DateTime.UtcNow;

            await db.SaveChangesAsync(ct);
        }

        private static BookingCourtResponseDto MapToDto(
            BookingCourt booking,
            Court court)
        {
            return new BookingCourtResponseDto
            {
                Id = booking.Id,
                CourtId = booking.CourtId,
                CourtName = court.Name,
                ClubId = court.ClubId,
                ClubName = court.Club?.Name ?? "",
                UserId = booking.UserId,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status,
                Notes = booking.Notes,
                CreatedAtUtc = booking.CreatedAtUtc
            };
        }
    }
}
