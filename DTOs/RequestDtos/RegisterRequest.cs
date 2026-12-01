using Booking.Api.Enum;
using System.ComponentModel.DataAnnotations;

namespace Booking.Api.DTOs
{
    public sealed class RegisterRequest
    {
        [Required, StringLength(120, MinimumLength = 2)]
        public string FullName { get; init; } = "";
        [Required, EmailAddress]
        public string Email { get; init; } = "";
        [Required, MinLength(10)]
        public string Password { get; init; } = "";

        public AccountType AccountType { get; set; } = AccountType.User;
    }

}
