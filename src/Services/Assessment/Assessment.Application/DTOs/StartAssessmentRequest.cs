using System.ComponentModel.DataAnnotations;

namespace Assessment.Application.DTOs;

public class StartAssessmentRequest
{
    /// <summary>
    /// Optional number of questions to include. Defaults to 5 (or the maximum available).
    /// </summary>
    [Range(1, 50)]
    public int? QuestionCount { get; set; }
}
