namespace Assessment.Application.DTOs;

/// <summary>
/// DTO representing an ongoing or completed assessment attempt returned to candidates.
/// </summary>
public class AssessmentAttemptDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsSubmitted { get; set; }
    public List<CandidateQuestionDto> Questions { get; set; } = new(); //candidate ques only not list<QuestionDto>
}
