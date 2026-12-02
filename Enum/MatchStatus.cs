namespace Booking.Api.Enum
{
    public enum MatchStatus
    {
        Open = 1,        // Players can join
        Full = 2,        // Maximum player limit reached
        InProgress = 3,  // Game has started
        Completed = 4,   // Game finished
        Cancelled = 5    // Host or admin cancelled the match
    }
}
