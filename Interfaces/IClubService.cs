using Booking.Api.DTOs.RequestDtos.CLub;
using Booking.Api.DTOs.ResponseDtos.CLub;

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
    }
}
