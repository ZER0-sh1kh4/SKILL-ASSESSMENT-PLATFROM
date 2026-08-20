using System.Security.Claims;
using Assessment.Application.DTOs;
using Assessment.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Common;

namespace Assessment.API.Controllers;

/// <summary>
/// Controller for retrieving assessment evaluation results.
/// Base Route: /api/assessments/results
/// </summary>
[ApiController]
[Route("api/assessments/results")]
public class ResultsController : ControllerBase
{
    private readonly ScoringService _scoringService;

    public ResultsController(ScoringService scoringService)
    {
        _scoringService = scoringService;
    }

    /// <summary>
    /// Gets the evaluation result of a specific assessment attempt.
    /// Endpoint: GET /api/assessments/results/{attemptId} (User/Admin)
    /// </summary>
    [Authorize]
    [HttpGet("{attemptId:guid}")]
    public async Task<IActionResult> GetResultByAttempt(Guid attemptId)
    {
        var result = await _scoringService.GetResultByAttemptIdAsync(attemptId);

        // Get user role from JWT claims
        var roleClaim = User.FindFirst(ClaimTypes.Role);
        if (roleClaim == null) { roleClaim = User.FindFirst("role"); }
        var userRole = roleClaim != null ? roleClaim.Value : null;

        // If user is not Admin, make sure they own this result
        if (userRole != "Admin")
        {
            var nameIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            var subClaim = User.FindFirst("sub");
            var userIdClaim = nameIdClaim != null ? nameIdClaim.Value : (subClaim != null ? subClaim.Value : null);

            bool parsed = Guid.TryParse(userIdClaim, out Guid currentUserId);
            if (!parsed || currentUserId != result.UserId)
            {
                return StatusCode(403, ApiResponse.FailureResponse("Forbidden: You can only view your own assessment results.", statusCode: 403));
            }
        }

        return Ok(ApiResponse<ResultResponse>.SuccessResponse(result, "Assessment result retrieved"));
    }

    /// <summary>
    /// Gets all assessment evaluation results for the current user.
    /// Endpoint: GET /api/assessments/results/me (User)
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyResults()
    {
        // Get the user ID from JWT claims
        var nameIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        var subClaim = User.FindFirst("sub");
        var userIdClaim = nameIdClaim != null ? nameIdClaim.Value : (subClaim != null ? subClaim.Value : null);

        bool parsed = Guid.TryParse(userIdClaim, out Guid userId);
        if (!parsed || userId == Guid.Empty)
        {
            return Unauthorized(ApiResponse.FailureResponse("Unauthorized access", statusCode: StatusCodes.Status401Unauthorized));
        }

        var results = await _scoringService.GetResultsByUserIdAsync(userId);
        return Ok(ApiResponse<IEnumerable<ResultResponse>>.SuccessResponse(results, "Assessment results retrieved"));
    }

    /// <summary>
    /// Gets all assessment evaluation results for a specified user.
    /// Endpoint: GET /api/assessments/admin/results/user/{userId} (Admin)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("/api/assessments/admin/results/user/{userId:guid}")]
    public async Task<IActionResult> GetResultsByUser(Guid userId)
    {
        var results = await _scoringService.GetResultsByUserIdAsync(userId);
        return Ok(ApiResponse<IEnumerable<ResultResponse>>.SuccessResponse(results, "User assessment results retrieved"));
    }

    /// <summary>
    /// Returns all assessment evaluation results in the system.
    /// Endpoint: GET /api/assessments/admin/results (Admin)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("/api/assessments/admin/results")]
    public async Task<IActionResult> GetAllResults()
    {
        var results = await _scoringService.GetAllResultsAsync();
        return Ok(ApiResponse<IEnumerable<ResultResponse>>.SuccessResponse(results, "All assessment results retrieved successfully"));
    }
}
