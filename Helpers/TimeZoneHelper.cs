namespace Booking.Api.Helpers;

public static class TimeZoneHelper
{
    public static readonly TimeZoneInfo NepalTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows()
                ? "Nepal Standard Time"
                : "Asia/Kathmandu");

    public static DateTime GetNepalTime()
    {
        return TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.UtcNow,
            NepalTimeZone);
    }

    public static DateOnly GetNepalDate()
    {
        return DateOnly.FromDateTime(GetNepalTime());
    }
}