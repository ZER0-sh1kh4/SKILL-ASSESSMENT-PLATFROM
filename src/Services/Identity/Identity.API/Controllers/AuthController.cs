using Identity.Application.DTOs;
using Identity.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Common;
using System.Security.Claims;

namespace Identity.API.Controllers;

/// <summary>
/// Controller handling authentication and identity management endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers a new user (Candidate or Admin).
    /// Endpoint: POST /api/auth/register (Anonymous)
    /// </summary>
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<UserResponse>.SuccessResponse(result, "User registered successfully", StatusCodes.Status201Created));
    }

    /// <summary>
    /// Authenticates a user and returns a JWT bearer token.
    /// Endpoint: POST /api/auth/login (Anonymous)
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return Ok(ApiResponse<UserResponse>.SuccessResponse(result, "Login successful"));
    }

    /// <summary>
    /// Retrieves the current authenticated user profile.
    /// Endpoint: GET /api/auth/me (User)
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        // Try to get the user ID from JWT claims (NameIdentifier first, fallback to "sub")
        var nameIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        var subClaim = User.FindFirst("sub");
        var userIdClaim = nameIdClaim != null ? nameIdClaim.Value : (subClaim != null ? subClaim.Value : null);

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized(ApiResponse.FailureResponse("Unauthorized access", statusCode: 401));
        }

        var parseSuccess = Guid.TryParse(userIdClaim, out var userId);
        if (!parseSuccess)
        {
            return Unauthorized(ApiResponse.FailureResponse("Unauthorized access", statusCode: 401));
        }

        var result = await _authService.GetUserByIdAsync(userId);
        return Ok(ApiResponse<UserResponse>.SuccessResponse(result, "User profile retrieved"));
    }

    /// <summary>
    /// Returns a list of all registered users in the system.
    /// Endpoint: GET /api/auth/admin/users (Admin)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("admin/users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var result = await _authService.GetAllUsersAsync();
        return Ok(ApiResponse<IEnumerable<UserResponse>>.SuccessResponse(result, "All users retrieved successfully"));
    }

    /// <summary>
    /// Updates the role of a specified user.
    /// Endpoint: PUT /api/auth/admin/users/{id}/role (Admin)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("admin/users/{id:guid}/role")]
    public async Task<IActionResult> UpdateUserRole(Guid id, [FromBody] UpdateRoleRequest request)
    {
        if (!request.Role.HasValue)
        {
            return BadRequest(ApiResponse.FailureResponse("A valid role is required.", statusCode: StatusCodes.Status400BadRequest));
        }

        var result = await _authService.UpdateUserRoleAsync(id, request.Role.Value);
        return Ok(ApiResponse<UserResponse>.SuccessResponse(result, $"User role updated to '{request.Role}'"));
    }
}
