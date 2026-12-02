using Booking.Api.Entities.Base;
using Booking.Api.Enum;

namespace Booking.Api.DTOs.RequestDtos.Court;

public class CourtResponse : BaseEntity
{
    //public int Id { get; set; }

    public Guid ClubId { get; set; }

    public string ClubName { get; set; } = "";

    public string Name { get; set; } = "";

    public SportType Sport { get; set; }

    public decimal PricePerHour { get; set; }

    public TimeOnly OpenTime { get; set; }

    public TimeOnly CloseTime { get; set; }

    public int SlotMinutes { get; set; }

    public bool IsIndoor { get; set; }

    public int MaxPlayers { get; set; }

    //public bool IsActive { get; set; }

    //public DateTime CreatedAtUtc { get; set; }
}