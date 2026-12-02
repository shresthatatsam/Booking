using Booking.Api.Entities.Base;
using Booking.Api.Enum;

namespace Booking.Api.Entities
{
    public class Court : BaseEntity
    {
        public Guid ClubId { get; set; }
        public Club? Club { get; set; }
        public string Name { get; set; } = "";
        public SportType Sport { get; set; }
        public decimal PricePerHour { get; set; } // NPR
        public TimeOnly OpenTime { get; set; } = new(6, 0);
        public TimeOnly CloseTime { get; set; } = new(21, 0);
        public int SlotMinutes { get; set; } = 60;
        public bool IsIndoor { get; set; }
        public int MaxPlayers { get; set; } = 4;
    }
}
