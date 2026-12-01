namespace Booking.Api.DTOs.RequestDtos.CLub
{
    public class CreateClubRequest
    {
        public string Name { get; set; } = "";

        public string Address { get; set; } = "";

        public string? PhoneNumber { get; set; }
    }
}
