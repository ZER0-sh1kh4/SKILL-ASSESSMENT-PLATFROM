using System.ComponentModel.DataAnnotations;

namespace Identity.Application.DTOs;
//request DTO
public class LoginRequest
{
    [Required]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
