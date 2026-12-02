using Booking.Api.DTOs.RequestDtos.CLub;
using Booking.Api.DTOs.ResponseDtos.CLub;
using EverestRemit.Api.DTOs;

namespace Booking.Api.Interfaces
{
    public interface IClubService
    {
        Task<ClubResponse> CreateAsync(
            string userId,
            CreateClubRequest request,
            CancellationToken ct);

        Task<IReadOnlyList<ClubResponse>> GetMyClubsAsync(
            string userId,
            CancellationToken ct);

        Task<bool> ApproveClubAsync(Guid clubId, CancellationToken ct);

        Task<PaginatedResponse<ClubResponse>> GetUnapprovedClubsAsync(int pageNumber, int pageSize, CancellationToken ct);
        Task<PaginatedResponse<ClubResponse>> GetApprovedClubsAsync(int pageNumber, int pageSize, CancellationToken ct);
    }
}
