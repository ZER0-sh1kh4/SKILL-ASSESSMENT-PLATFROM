using System.ComponentModel.DataAnnotations; //import validation attributes
using Identity.Domain.Enums;

namespace Identity.Application.DTOs;
 //request DTO
public class RegisterRequest
{
    [Required]
   // [StringLength(50, MinimumLength = 3)]

    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;
}
