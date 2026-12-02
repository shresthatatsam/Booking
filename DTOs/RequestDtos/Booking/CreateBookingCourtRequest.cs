using System.ComponentModel.DataAnnotations;

namespace Booking.Api.DTOs.RequestDtos.Booking
{
    public class CreateBookingCourtRequest
    {
        [Required]
        public Guid CourtId { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}
