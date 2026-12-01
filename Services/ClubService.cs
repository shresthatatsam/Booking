
using Booking.Api.Data;
using Booking.Api.Entities;
using Booking.Api.Interfaces;
using Booking.Api.DTOs.RequestDtos.CLub;
using Booking.Api.DTOs.ResponseDtos.CLub;
using Microsoft.EntityFrameworkCore;

namespace Booking.Api.Services;

public class ClubService(ApplicationDbContext db) : IClubService
{
    public async Task<ClubResponse> CreateAsync(
        string userId,
        CreateClubRequest request,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Club name is required.");

        if (string.IsNullOrWhiteSpace(request.Address))
            throw new ArgumentException("Club address is required.");

        var club = new Club
        {
            Name = request.Name.Trim(),
            OwnerUserId = userId,
            Address = request.Address.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : request.PhoneNumber.Trim(),
            IsApproved = false
        };

        db.Clubs.Add(club);

        await db.SaveChangesAsync(ct);

        return new ClubResponse
        {
            Id = club.Id,
            Name = club.Name,
            OwnerUserId = club.OwnerUserId,
            Address = club.Address,
            PhoneNumber = club.PhoneNumber,
            IsApproved = club.IsApproved,
            IsActive = club.IsActive,
            CreatedAtUtc = club.CreatedAtUtc
        };
    }

    public async Task<IReadOnlyList<ClubResponse>> GetMyClubsAsync(
        string userId,
        CancellationToken ct)
    {
        return await db.Clubs
            .AsNoTracking()
            .Where(x => x.OwnerUserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new ClubResponse
            {
                Id = x.Id,
                Name = x.Name,
                OwnerUserId = x.OwnerUserId,
                Address = x.Address,
                PhoneNumber = x.PhoneNumber,
                IsApproved = x.IsApproved,
                IsActive = x.IsActive,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync(ct);
    }
}

