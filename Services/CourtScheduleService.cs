
using Booking.Api.Data;
using Booking.Api.DTOs.ResponseDtos.Court;
using Booking.Api.Enum;
using Booking.Api.Helpers;
using Booking.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Booking.Api.Services;

public class CourtScheduleService(ApplicationDbContext db)
    : ICourtScheduleService
{
    public async Task<CourtDailyScheduleDto> GetDailyScheduleAsync(
        Guid courtId,
        DateOnly? date,
        CancellationToken ct)
    {
        // Use today's Nepal date if no date is provided.
        DateOnly scheduleDate = date ?? TimeZoneHelper.GetNepalDate();

        var court = await db.Courts
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.Id == courtId && c.IsActive,
                ct);

        if (court == null)
            throw new KeyNotFoundException("Court not found.");

        if (court.SlotMinutes <= 0)
            throw new InvalidOperationException(
                "Court slot duration is invalid.");

        var openingTime = court.OpenTime;
        var closingTime = court.CloseTime;

        if (closingTime <= openingTime)
            throw new InvalidOperationException(
                "Court closing time must be after opening time.");

        // Convert Nepal local day boundaries to UTC.
        var dayStartUtc = TimeZoneInfo.ConvertTimeToUtc(
            scheduleDate.ToDateTime(TimeOnly.MinValue),
            TimeZoneHelper.NepalTimeZone);

        var dayEndUtc = TimeZoneInfo.ConvertTimeToUtc(
            scheduleDate.AddDays(1).ToDateTime(TimeOnly.MinValue),
            TimeZoneHelper.NepalTimeZone);

        // Get pending and confirmed bookings.
        var bookings = await db.BookingCourts
            .AsNoTracking()
            .Where(b =>
                b.CourtId == courtId &&
                b.StartTime < dayEndUtc &&
                b.EndTime > dayStartUtc &&
                (
                    b.Status == BookingCourtStatus.PendingPayment ||
                    b.Status == BookingCourtStatus.Confirmed
                ))
            .Select(b => new
            {
                b.StartTime,
                b.EndTime,
                b.Status
            })
            .ToListAsync(ct);

        var slots = new List<CourtTimeSlotDto>();

        var currentTime = openingTime;

        while (currentTime.AddMinutes(court.SlotMinutes) <= closingTime)
        {
            var slotStart = currentTime;
            var slotEnd = currentTime.AddMinutes(court.SlotMinutes);

            // Convert slot times from Nepal local time to UTC.
            var slotStartUtc = TimeZoneInfo.ConvertTimeToUtc(
                scheduleDate.ToDateTime(slotStart),
                TimeZoneHelper.NepalTimeZone);

            var slotEndUtc = TimeZoneInfo.ConvertTimeToUtc(
                scheduleDate.ToDateTime(slotEnd),
                TimeZoneHelper.NepalTimeZone);

            // Find reservations overlapping this slot.
            var overlappingBookings = bookings
                .Where(b =>
                    b.StartTime < slotEndUtc &&
                    b.EndTime > slotStartUtc)
                .ToList();

            // Count unpaid reservations.
            var reservationCount = overlappingBookings.Count(b =>
                b.Status == BookingCourtStatus.PendingPayment);

            // Only a confirmed (paid) booking makes the slot unavailable.
            var isBooked = overlappingBookings.Any(b =>
                b.Status == BookingCourtStatus.Confirmed);

            slots.Add(new CourtTimeSlotDto
            {
                StartTime = slotStart,
                EndTime = slotEnd,
                ReservationCount = reservationCount,
                IsBooked = isBooked
            });

            currentTime = slotEnd;
        }

        var openingTimeUtc = TimeZoneInfo.ConvertTimeToUtc(
            scheduleDate.ToDateTime(openingTime),
            TimeZoneHelper.NepalTimeZone);

        var closingTimeUtc = TimeZoneInfo.ConvertTimeToUtc(
            scheduleDate.ToDateTime(closingTime),
            TimeZoneHelper.NepalTimeZone);

        return new CourtDailyScheduleDto
        {
            CourtId = court.Id,
            Date = scheduleDate,

            TotalBookings = bookings.Count(b =>
                b.StartTime < closingTimeUtc &&
                b.EndTime > openingTimeUtc),

            Slots = slots
        };
    }
}
