using Booking.Api.Entities.Base;

namespace Booking.Api.Entities
{
    public class OpenMatchParticipant : BaseEntity
    {
        public Guid OpenMatchId { get; set; }
        public OpenMatch? OpenMatch { get; set; }

        public string UserId { get; set; } = "";
        public ApplicationUser? User { get; set; }

    }
}
