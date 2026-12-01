using Booking.Api.DTOs;
using Booking.Api.Entities;
namespace Booking.Api.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest r, CancellationToken ct);
    Task<AuthResponse> LoginAsync(LoginRequest r, CancellationToken ct);
    Task<AuthResponse> RefreshAsync(
       RefreshRequest request,
       CancellationToken ct);

    Task LogoutAsync(
        RefreshRequest request,
        CancellationToken ct);

    Task ForgotPasswordAsync(
    ForgotPasswordRequest request,
    CancellationToken ct);

    Task ResetPasswordAsync(
        ResetPasswordRequest request,
        CancellationToken ct);
}
