namespace Assessment.Domain.Entities;

public class AssessmentResult
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AssessmentAttemptId { get; set; }
    public Guid UserId { get; set; }
    public int TotalScore { get; set; }
    public int MaxPossibleScore { get; set; }
    public double Percentage { get; set; } //double is used as double(totalScore) avoids interger division issues when calculating percentage
    public bool Passed { get; set; } //passing score is 60% or above, failing score is below 60%
    public DateTime EvaluatedAt { get; set; } = DateTime.UtcNow;
}
