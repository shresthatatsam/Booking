using Booking.Api.Entities.Base;
using Booking.Api.Enum;

namespace Booking.Api.Entities
{
    public class BookingCourt :BaseEntity
    {
        public Guid CourtId { get; set; }
        public Court? Court { get; set; }

        // Use the same ID type as ApplicationUser.
        public string UserId { get; set; } = "";
        public ApplicationUser? User { get; set; }

        // Store booking times in UTC.
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public decimal TotalPrice { get; set; }

        public BookingCourtStatus Status { get; set; } = BookingCourtStatus.PendingPayment;

        public string? Notes { get; set; }

        public DateTime? CancelledAtUtc { get; set; }

        // Optional: not every booking needs an OpenMatch.
        public OpenMatch? OpenMatch { get; set; }
        public ICollection<PrivateBookingParticipant> Participants { get; set; }
        = new List<PrivateBookingParticipant>();
    }
}
