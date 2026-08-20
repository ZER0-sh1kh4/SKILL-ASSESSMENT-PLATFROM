using Assessment.Domain.Enums;

namespace Assessment.Application.DTOs;

/// <summary>
/// DTO representing a question sent to candidates taking an assessment (omits CorrectOption to prevent cheating).
/// </summary>
/// 
//response DTO
public class CandidateQuestionDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public int Points { get; set; } = 1;
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
}
//correct option should not be included in this DTO only in QuestionDto for admin and in Question entity for database.