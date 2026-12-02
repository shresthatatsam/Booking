using Booking.Api.Entities.Base;
using Booking.Api.Enum;

namespace Booking.Api.DTOs.ResponseDtos.Booking
{
    public class BookingCourtResponseDto : BaseEntity
    {
        public Guid CourtId { get; set; }
        public string CourtName { get; set; } = "";

        public Guid ClubId { get; set; }
        public string ClubName { get; set; } = "";

        public string UserId { get; set; } = "";

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public decimal TotalPrice { get; set; }

        public BookingCourtStatus Status { get; set; }

        public string? Notes { get; set; }

    }
}
