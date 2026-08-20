using System.ComponentModel.DataAnnotations;
using Identity.Domain.Enums;

namespace Identity.Application.DTOs;

/// <summary>
/// Request model for updating a user's role.
/// </summary>
public class UpdateRoleRequest
{
    [Required]
    [EnumDataType(typeof(UserRole))]
    public UserRole? Role { get; set; }  // ? is used  so if deafault value is not provided, it will be null and validation will fail
}
