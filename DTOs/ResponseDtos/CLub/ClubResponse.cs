using Booking.Api.Entities.Base;

namespace Booking.Api.DTOs.ResponseDtos.CLub
{
    public class ClubResponse: BaseEntity
    {
        //public int Id { get; set; }

        public string Name { get; set; } = "";

        public string OwnerUserId { get; set; } = "";

        public string Address { get; set; } = "";

        public string? PhoneNumber { get; set; }

        public bool IsApproved { get; set; }

        //public bool IsActive { get; set; }

        //public DateTime CreatedAtUtc { get; set; }
    }
}
