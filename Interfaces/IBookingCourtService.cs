using Booking.Api.DTOs.RequestDtos.Booking;
using Booking.Api.DTOs.ResponseDtos.Booking;

namespace Booking.Api.Interfaces
{
    public interface IBookingCourtService
    {
        Task<BookingCourtResponseDto> CreateAsync(
        string userId,
        CreateBookingCourtRequest request,
        CancellationToken ct);

        Task<List<BookingCourtResponseDto>> GetMyBookingsAsync(
            string userId,
            CancellationToken ct);

        Task<BookingCourtResponseDto?> GetByIdAsync(
            Guid bookingId,
            string userId,
            CancellationToken ct);

        Task CancelAsync(
            Guid bookingId,
            string userId,
            CancellationToken ct);

    }
}
