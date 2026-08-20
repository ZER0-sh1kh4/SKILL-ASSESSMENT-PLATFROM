using System.ComponentModel.DataAnnotations;
using Assessment.Domain.Enums;

namespace Assessment.Application.DTOs;

//admin dto
public class QuestionDto
{
    public Guid Id { get; set; }

    [Required, StringLength(500)]
    public string Text { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string OptionA { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string OptionB { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string OptionC { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string OptionD { get; set; } = string.Empty;

    [Required, RegularExpression("^[A-Da-d]$", ErrorMessage = "Correct option must be A, B, C, or D.")] //regex allows only A, B, C, or D (case insensitive)
    public string CorrectOption { get; set; } = string.Empty;

    [Range(1, 100)]
    public int Points { get; set; } = 1;
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
}

//design limitation: one dto for create and update
//createQuestionDto with no ID , updateQuestionReqguestDto with no id (id comes from route) and QuestinResponseDto with id and question details (for response)
