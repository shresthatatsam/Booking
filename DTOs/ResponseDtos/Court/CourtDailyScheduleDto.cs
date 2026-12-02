namespace Booking.Api.DTOs.ResponseDtos.Court
{
    public class CourtDailyScheduleDto
    {
        public Guid CourtId { get; set; }

        public DateOnly Date { get; set; }

        public int TotalBookings { get; set; }

        public List<CourtTimeSlotDto> Slots { get; set; } = new();
    }
}
