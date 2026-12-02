using Booking.Api.DTOs.RequestDtos.Court;

namespace Booking.Api.Interfaces;

public interface ICourtService
{
    Task<CourtResponse> CreateAsync(
        string userId,
        CreateCourtRequest request,
        CancellationToken ct);

    Task<IReadOnlyList<CourtResponse>> GetMyCourtsAsync(
        string userId,
        Guid clubId,
        CancellationToken ct);

    Task<CourtResponse?> GetByIdAsync(
        string userId,
        Guid courtId,
        CancellationToken ct);
}