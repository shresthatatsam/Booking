using Booking.Api.Entities.Base;
using Booking.Api.Enum;

namespace Booking.Api.Entities
{
    public class PrivateBookingParticipant :BaseEntity
    {
        public Guid BookingCourtId { get; set; }
        public BookingCourt? BookingCourt { get; set; }

        // Null until the invited person registers or accepts
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        // Used when inviting someone who doesn't have an account
        public string? InvitedPhoneNumber { get; set; }

        public decimal AmountToPay { get; set; }

        public ParticipantStatus Status { get; set; } = ParticipantStatus.Invited;

        public DateTime? PaidAtUtc { get; set; }
    }
}
