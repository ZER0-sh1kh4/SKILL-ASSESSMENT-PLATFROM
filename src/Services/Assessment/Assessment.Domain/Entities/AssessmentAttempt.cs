namespace Assessment.Domain.Entities;

public class AssessmentAttempt
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public bool IsSubmitted { get; set; } = false;
    public List<Question> Questions { get; set; } = new(); //no of questions in the assessment
}
