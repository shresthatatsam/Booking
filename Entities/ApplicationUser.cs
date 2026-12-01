using Microsoft.AspNetCore.Identity;
namespace Booking.Api.Entities;
public sealed class ApplicationUser : IdentityUser 
{ 
    public string FullName {get;set;}="";
    public string PhoneNumber { get; set; } = "";
    public DateTime CreatedAtUtc {get;set;}=DateTime.UtcNow;
    public bool IsActive {get;set;}=true; 
   
}