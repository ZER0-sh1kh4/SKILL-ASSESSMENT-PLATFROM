using Identity.Domain.Enums;

namespace Identity.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid(); //unique identifier for the user 
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Candidate; // UserRole is taken from enums(candidate by default)
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
