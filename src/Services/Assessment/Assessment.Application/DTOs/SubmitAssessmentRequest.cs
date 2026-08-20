using System.ComponentModel.DataAnnotations;

namespace Assessment.Application.DTOs;

public class AnswerSubmission
{
    [Required]
    public Guid QuestionId { get; set; }

    [Required]
    [RegularExpression("^[A-Da-d]$", ErrorMessage = "Selected option must be A, B, C, or D.")]
    public string SelectedOption { get; set; } = string.Empty;
}
//request DTO

public class SubmitAssessmentRequest
{
    public Guid AssessmentAttemptId { get; set; }

    [Required]
   // [MinLength(1, ErrorMessage = "At least one answer must be provided.")]
    public List<AnswerSubmission> Answers { get; set; } = new();
}
