using System.ComponentModel.DataAnnotations;

namespace Booking.Api.DTOs
{
    public sealed class LoginRequest
    {
        [Required, EmailAddress]
        public string Email { get; init; } = "";
        
        [Required]
        public string Password { get; init; } = "";
    }

}
