using Booking.Api.DTOs.ResponseDtos.Court;

namespace Booking.Api.Interfaces
{
    public interface ICourtScheduleService
    {
        Task<CourtDailyScheduleDto> GetDailyScheduleAsync(
        Guid courtId,
        DateOnly? date,
        CancellationToken ct);
    }
}
