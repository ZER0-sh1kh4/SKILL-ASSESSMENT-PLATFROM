using Assessment.Application.DTOs;
using Assessment.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Common;

namespace Assessment.API.Controllers;

/// <summary>
/// Controller for managing assessment questions (Admin only).
/// Base Route: /api/assessments/admin/questions
/// </summary>
[ApiController]
[Route("api/assessments/admin/questions")]
public class QuestionsController : ControllerBase
{
    private readonly QuestionService _questionService;

    public QuestionsController(QuestionService questionService)
    {
        _questionService = questionService;
    }

    /// <summary>
    /// Gets all assessment questions.
    /// Endpoint: GET /api/assessments/questions (Admin)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var questions = await _questionService.GetAllQuestionsAsync();
        return Ok(ApiResponse<IEnumerable<QuestionDto>>.SuccessResponse(questions, "Questions retrieved successfully"));
    }

    /// <summary>
    /// Gets a single question by ID.
    /// Endpoint: GET /api/assessments/questions/{id} (Admin)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var question = await _questionService.GetQuestionByIdAsync(id);
        return Ok(ApiResponse<QuestionDto>.SuccessResponse(question, "Question retrieved successfully"));
    }

    /// <summary>
    /// Creates a new assessment question.
    /// Endpoint: POST /api/assessments/questions (Admin)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] QuestionDto dto)
    {
        var created = await _questionService.CreateQuestionAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ApiResponse<QuestionDto>.SuccessResponse(created, "Question created successfully", 201));
    }

    /// <summary>
    /// Updates an existing assessment question.
    /// Endpoint: PUT /api/assessments/questions/{id} (Admin)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] QuestionDto dto)
    {
        var updated = await _questionService.UpdateQuestionAsync(id, dto);
        return Ok(ApiResponse<QuestionDto>.SuccessResponse(updated, "Question updated successfully"));
    }

    /// <summary>
    /// Deletes an assessment question by ID.
    /// Endpoint: DELETE /api/assessments/questions/{id} (Admin)
    /// </summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _questionService.DeleteQuestionAsync(id);
        return Ok(ApiResponse.SuccessResponse("Question deleted successfully"));
    }
}
