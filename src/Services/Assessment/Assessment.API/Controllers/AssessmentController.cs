using System.Security.Claims;
using Assessment.Application.DTOs;
using Assessment.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Common;

namespace Assessment.API.Controllers;

/// <summary>
/// Controller handling assessment attempt lifecycle (Start, Submit).
/// Base Route: /api/assessments
/// </summary>
[ApiController]
[Route("api/assessments")]
public class AssessmentController : ControllerBase
{
    private readonly AssessmentService _assessmentService;
    private readonly ScoringService _scoringService;

    public AssessmentController(AssessmentService assessmentService, ScoringService scoringService)
    {
        _assessmentService = assessmentService;
        _scoringService = scoringService;
    }

    /// <summary>
    /// Starts a new assessment attempt for the current authenticated user.
    /// Endpoint: POST /api/assessments/start (User)
    /// </summary>
    [Authorize]
    [HttpPost("start")]
    public async Task<IActionResult> Start([FromBody] StartAssessmentRequest? request)
    {
        if (request == null)
        {
            request = new StartAssessmentRequest();
        }

        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(ApiResponse.FailureResponse("Unauthorized access", statusCode: 401));
        }

        var attempt = await _assessmentService.StartAssessmentAsync(userId.Value, request);
        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<AssessmentAttemptDto>.SuccessResponse(attempt, "Assessment started successfully", StatusCodes.Status201Created));
    }

    /// <summary>
    /// Submits an assessment attempt for evaluation and scoring.
    /// Endpoint: POST /api/assessments/submit (User)
    /// </summary>
    [Authorize]
    [HttpPost("submit")]
    public async Task<IActionResult> Submit([FromBody] SubmitAssessmentRequest request)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized(ApiResponse.FailureResponse("Unauthorized access", statusCode: 401));
        }

        bool isAdmin = User.IsInRole("Admin");
        var result = await _scoringService.SubmitAndScoreAssessmentAsync(userId.Value, isAdmin, request);
        return Ok(ApiResponse<ResultResponse>.SuccessResponse(result, "Assessment submitted and evaluated successfully"));
    }

    /// <summary>
    /// Gets details of an ongoing or completed assessment attempt.
    /// Endpoint: GET /api/assessments/attempt/{attemptId} (User)
    /// </summary>
    [Authorize]
    [HttpGet("attempt/{attemptId:guid}")]
    public async Task<IActionResult> GetAttempt(Guid attemptId)
    {
        var attempt = await _assessmentService.GetAttemptAsync(attemptId);

        // Get the current user's role from JWT
        var roleClaim = User.FindFirst(ClaimTypes.Role);
        if (roleClaim == null) { roleClaim = User.FindFirst("role"); }
        var userRole = roleClaim != null ? roleClaim.Value : null;

        // If the user is not an Admin, check that they own this attempt
        if (userRole != "Admin")
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null || currentUserId.Value != attempt.UserId)
            {
                return StatusCode(403, ApiResponse.FailureResponse("Forbidden: You can only access your own assessment attempts.", statusCode: 403));
            }
        }

        return Ok(ApiResponse<AssessmentAttemptDto>.SuccessResponse(attempt, "Assessment attempt retrieved"));
    }

    // Helper: reads the user ID from JWT claims and returns it, or null if not found
    private Guid? GetCurrentUserId()
    {
        var nameIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        var subClaim = User.FindFirst("sub");
        var userIdClaim = nameIdClaim != null ? nameIdClaim.Value : (subClaim != null ? subClaim.Value : null);

        bool parsed = Guid.TryParse(userIdClaim, out Guid userId);
        if (parsed && userId != Guid.Empty)
        {
            return userId;
        }
        return null;
    }
}
