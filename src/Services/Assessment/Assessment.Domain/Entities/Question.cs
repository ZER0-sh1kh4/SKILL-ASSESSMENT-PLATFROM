using Assessment.Domain.Enums;

namespace Assessment.Domain.Entities;

public class Question
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Text { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public string CorrectOption { get; set; } = string.Empty;
    public int Points { get; set; } = 1;
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
