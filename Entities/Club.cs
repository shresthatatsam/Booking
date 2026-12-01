using Booking.Api.Entities.Base;

namespace Booking.Api.Entities
{
    public class Club : BaseEntity
    {

        public string Name { get; set; } = "";

        public string OwnerUserId { get; set; } = "";

        public ApplicationUser? Owner { get; set; }

        public string Address { get; set; } = "";

        public string? PhoneNumber { get; set; }

        public bool IsApproved { get; set; }

        public ICollection<Court> Courts { get; set; } = new List<Court>();
    }
}
