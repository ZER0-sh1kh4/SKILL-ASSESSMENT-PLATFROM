namespace Assessment.Application.DTOs;

//response DTO
public class ResultResponse
{
    public Guid Id { get; set; }
    public Guid AssessmentAttemptId { get; set; }
    public Guid UserId { get; set; }
    public int TotalScore { get; set; }
    public int MaxPossibleScore { get; set; }
    public double Percentage { get; set; }
    public bool Passed { get; set; }
    public DateTime EvaluatedAt { get; set; }
}
