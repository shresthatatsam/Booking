using Booking.Api.Entities.Base;
using Booking.Api.Enum;

namespace Booking.Api.Entities
{
    public class OpenMatch : BaseEntity
    {
        public Guid BookingId { get; set; }
        public BookingCourt? Booking { get; set; }

        // Includes the host.
        public int MaxPlayers { get; set; }

        public decimal PricePerPlayer { get; set; }

        public string? Description { get; set; }

        public MatchStatus Status { get; set; }
            = MatchStatus.Open;

        // Other players, excluding the host.
        public ICollection<OpenMatchParticipant> Participants { get; set; }
            = new List<OpenMatchParticipant>();
    }
}
