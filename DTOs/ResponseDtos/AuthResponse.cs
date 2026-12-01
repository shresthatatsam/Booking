namespace Booking.Api.DTOs
{
    public sealed record AuthResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string UserId,
    string Email,
    string FullName,
    string[] Roles,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc
);
}
