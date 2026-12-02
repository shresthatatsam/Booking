namespace Booking.Api.DTOs.ResponseDtos.Court
{
    public class CourtTimeSlotDto
    {
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        // Number of users who have reserved this slot
        public int ReservationCount { get; set; }

        // Only a successful payment makes it fully booked
        public bool IsBooked { get; set; }
    }
}
