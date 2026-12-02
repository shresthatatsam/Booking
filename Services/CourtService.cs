using Booking.Api.Data;
using Booking.Api.DTOs.RequestDtos.Court;
using Booking.Api.Entities;
using Booking.Api.Interfaces;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Booking.Api.Services;

public class CourtService(ApplicationDbContext db) : ICourtService
{
    public async Task<CourtResponse> CreateAsync(string userId,CreateCourtRequest request,CancellationToken ct)
    {
        // Validate court name
        //if (string.IsNullOrWhiteSpace(request.Name))
        //    throw new ArgumentException("Court name is required.");

        //// Validate price
        //if (request.PricePerHour < 0)
        //    throw new ArgumentException("Price cannot be negative.");

        //// Validate opening and closing times
        //if (request.OpenTime >= request.CloseTime)
        //    throw new ArgumentException(
        //        "Opening time must be earlier than closing time.");

        //// Validate slot duration
        //if (request.SlotMinutes <= 0 || request.SlotMinutes > 240)
        //    throw new ArgumentException(
        //        "Slot duration must be between 1 and 240 minutes.");

        //// Validate maximum players
        //if (request.MaxPlayers <= 0 || request.MaxPlayers > 100)
        //    throw new ArgumentException(
        //        "Maximum players must be between 1 and 100.");

        //// Check if club exists and belongs to the current user
        //var club = await db.Clubs
        //    .FirstOrDefaultAsync(
        //        x => x.Id == request.ClubId
        //             && x.OwnerUserId == userId
        //             && x.IsActive,
        //        ct);

        //if (club is null)
        //    throw new ArgumentException(
        //        "Club not found or you do not have permission to manage it.");

        //// Create court
        //var court = new Court
        //{
        //    ClubId = club.Id,
        //    Name = request.Name.Trim(),
        //    Sport = request.Sport,
        //    PricePerHour = request.PricePerHour,
        //    OpenTime = request.OpenTime,
        //    CloseTime = request.CloseTime,
        //    SlotMinutes = request.SlotMinutes,
        //    IsIndoor = request.IsIndoor,
        //    MaxPlayers = request.MaxPlayers
        //};

        //db.Courts.Add(court);

        //await db.SaveChangesAsync(ct);

        //return new CourtResponse
        //{
        //    Id = court.Id,
        //    ClubId = court.ClubId,
        //    ClubName = club.Name,
        //    Name = court.Name,
        //    Sport = court.Sport,
        //    PricePerHour = court.PricePerHour,
        //    OpenTime = court.OpenTime,
        //    CloseTime = court.CloseTime,
        //    SlotMinutes = court.SlotMinutes,
        //    IsIndoor = court.IsIndoor,
        //    MaxPlayers = court.MaxPlayers,
        //    IsActive = court.IsActive,
        //    CreatedAtUtc = court.CreatedAtUtc
        //};

        return new CourtResponse();
    }

    public async Task<IReadOnlyList<CourtResponse>> GetMyCourtsAsync(string userId,int clubId,CancellationToken ct)
    {
        return await db.Courts
            .AsNoTracking()
            .Where(x =>
                x.ClubId == clubId &&
                x.Club!.OwnerUserId == userId &&
                x.Club.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new CourtResponse
            {
                Id = x.Id,
                ClubId = x.ClubId,
                ClubName = x.Club!.Name,
                Name = x.Name,
                Sport = x.Sport,
                PricePerHour = x.PricePerHour,
                OpenTime = x.OpenTime,
                CloseTime = x.CloseTime,
                SlotMinutes = x.SlotMinutes,
                IsIndoor = x.IsIndoor,
                MaxPlayers = x.MaxPlayers,
                IsActive = x.IsActive,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(ct);
    }

    public async Task<CourtResponse?> GetByIdAsync(
        string userId,
        int courtId,
        CancellationToken ct)
    {
        return new CourtResponse();
        //return await db.Courts
        //    .AsNoTracking()
        //    .Where(x =>
        //        x.Id == courtId &&
        //        x.Club!.OwnerUserId == userId &&
        //        x.Club.IsActive)
        //    .Select(x => new CourtResponse
        //    {
        //        Id = x.Id,
        //        ClubId = x.ClubId,
        //        ClubName = x.Club!.Name,
        //        Name = x.Name,
        //        Sport = x.Sport,
        //        PricePerHour = x.PricePerHour,
        //        OpenTime = x.OpenTime,
        //        CloseTime = x.CloseTime,
        //        SlotMinutes = x.SlotMinutes,
        //        IsIndoor = x.IsIndoor,
        //        MaxPlayers = x.MaxPlayers,
        //        IsActive = x.IsActive,
        //        CreatedAtUtc = x.CreatedAtUtc
        //    })
        //    .FirstOrDefaultAsync(ct);
    }
}