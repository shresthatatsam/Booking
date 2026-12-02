
using Booking.Api.Data;
using Booking.Api.DTOs.RequestDtos.CLub;
using Booking.Api.DTOs.ResponseDtos.CLub;
using Booking.Api.Entities;
using Booking.Api.Interfaces;
using EverestRemit.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Booking.Api.Services;

public class ClubService(ApplicationDbContext db) : IClubService
{
    public async Task<ClubResponse> CreateAsync(string userId, CreateClubRequest request, CancellationToken ct)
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

    public async Task<IReadOnlyList<ClubResponse>> GetMyClubsAsync(string userId,CancellationToken ct)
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

        public async Task<bool> ApproveClubAsync(int clubId, CancellationToken ct)
        {
            //var club = await db.Clubs
            //    .FirstOrDefaultAsync(x => x.Id == clubId, ct);

            //if (club == null)
            //    return false;

            //if (club.IsApproved)
            //    return true;

            //club.IsApproved = true;

            //await db.SaveChangesAsync(ct);

            return true;
        }


    public async Task<PaginatedResponse<ClubResponse>> GetUnapprovedClubsAsync(int pageNumber,int pageSize, CancellationToken ct)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Clubs
            .AsNoTracking()
            .Where(x => !x.IsApproved);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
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

        return new PaginatedResponse<ClubResponse>
        {
            Items = items,
            Pagination = new PaginationMetadata
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            }
        };
    }

    public async Task<PaginatedResponse<ClubResponse>> GetApprovedClubsAsync(int pageNumber, int pageSize, CancellationToken ct)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Clubs
            .AsNoTracking()
            .Where(x => x.IsApproved);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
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

        return new PaginatedResponse<ClubResponse>
        {
            Items = items,
            Pagination = new PaginationMetadata
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            }
        };
    }



}

