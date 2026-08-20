using Assessment.Application.DTOs;
using Assessment.Application.Interfaces;
using Assessment.Application.Services;
using Assessment.Domain.Entities;
using Assessment.Domain.Enums;
using Common.Exceptions;
using Moq;
using Xunit;

namespace Assessment.Tests;

public class QuestionServiceTests
{
    private readonly Mock<IQuestionRepository> _questionRepoMock;
    private readonly QuestionService _questionService;

    public QuestionServiceTests()
    {
        _questionRepoMock = new Mock<IQuestionRepository>();
        _questionService = new QuestionService(_questionRepoMock.Object);
    }

    [Fact]
    public async Task GetAllQuestionsAsync_ShouldReturnAllQuestions()
    {
        // Arrange
        var questions = new List<Question>
        {
            new() { Id = Guid.NewGuid(), Text = "Q1", OptionA = "A", OptionB = "B", OptionC = "C", OptionD = "D", CorrectOption = "A", Points = 10, Difficulty = DifficultyLevel.Easy },
            new() { Id = Guid.NewGuid(), Text = "Q2", OptionA = "A", OptionB = "B", OptionC = "C", OptionD = "D", CorrectOption = "B", Points = 10, Difficulty = DifficultyLevel.Medium }
        };
        _questionRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(questions);

        // Act
        var result = await _questionService.GetAllQuestionsAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetQuestionByIdAsync_ShouldReturnQuestion_WhenFound()
    {
        // Arrange
        var questionId = Guid.NewGuid();
        var question = new Question
        {
            Id = questionId,
            Text = "What is DI?",
            OptionA = "A", OptionB = "B", OptionC = "C", OptionD = "D",
            CorrectOption = "A",
            Points = 10,
            Difficulty = DifficultyLevel.Easy
        };
        _questionRepoMock.Setup(r => r.GetByIdAsync(questionId)).ReturnsAsync(question);

        // Act
        var result = await _questionService.GetQuestionByIdAsync(questionId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(questionId, result.Id);
        Assert.Equal("What is DI?", result.Text);
    }

    [Fact]
    public async Task GetQuestionByIdAsync_ShouldThrowNotFoundException_WhenNotFound()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        _questionRepoMock.Setup(r => r.GetByIdAsync(missingId)).ReturnsAsync((Question?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _questionService.GetQuestionByIdAsync(missingId));
    }

    [Fact]
    public async Task CreateQuestionAsync_ShouldCreateAndReturnQuestion()
    {
        // Arrange
        var dto = new QuestionDto
        {
            Text = "What is SOLID?",
            OptionA = "A software pattern",
            OptionB = "A design principle set",
            OptionC = "A testing framework",
            OptionD = "A database paradigm",
            CorrectOption = "b",
            Points = 10,
            Difficulty = DifficultyLevel.Medium
        };

        // Act
        var result = await _questionService.CreateQuestionAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("What is SOLID?", result.Text);
        Assert.Equal("B", result.CorrectOption); // Verify uppercased
        _questionRepoMock.Verify(r => r.AddAsync(It.IsAny<Question>()), Times.Once);
    }

    [Fact]
    public async Task UpdateQuestionAsync_ShouldUpdateAndReturnQuestion_WhenFound()
    {
        // Arrange
        var questionId = Guid.NewGuid();
        var existingQuestion = new Question
        {
            Id = questionId,
            Text = "Old text",
            OptionA = "A", OptionB = "B", OptionC = "C", OptionD = "D",
            CorrectOption = "A",
            Points = 5,
            Difficulty = DifficultyLevel.Easy
        };
        var updateDto = new QuestionDto
        {
            Text = "Updated text",
            OptionA = "X", OptionB = "Y", OptionC = "Z", OptionD = "W",
            CorrectOption = "c",
            Points = 15,
            Difficulty = DifficultyLevel.Hard
        };

        _questionRepoMock.Setup(r => r.GetByIdAsync(questionId)).ReturnsAsync(existingQuestion);

        // Act
        var result = await _questionService.UpdateQuestionAsync(questionId, updateDto);

        // Assert
        Assert.Equal("Updated text", result.Text);
        Assert.Equal("C", result.CorrectOption); // Verify uppercased
        Assert.Equal(15, result.Points);
        _questionRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Question>()), Times.Once);
    }

    [Fact]
    public async Task UpdateQuestionAsync_ShouldThrowNotFoundException_WhenQuestionNotFound()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        _questionRepoMock.Setup(r => r.GetByIdAsync(missingId)).ReturnsAsync((Question?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _questionService.UpdateQuestionAsync(missingId, new QuestionDto()));
    }

    [Fact]
    public async Task DeleteQuestionAsync_ShouldCallDelete_WhenQuestionExists()
    {
        // Arrange
        var questionId = Guid.NewGuid();
        var question = new Question { Id = questionId, Text = "Q", CorrectOption = "A" };
        _questionRepoMock.Setup(r => r.GetByIdAsync(questionId)).ReturnsAsync(question);

        // Act
        await _questionService.DeleteQuestionAsync(questionId);

        // Assert
        _questionRepoMock.Verify(r => r.DeleteAsync(questionId), Times.Once);
    }

    [Fact]
    public async Task DeleteQuestionAsync_ShouldThrowNotFoundException_WhenQuestionNotFound()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        _questionRepoMock.Setup(r => r.GetByIdAsync(missingId)).ReturnsAsync((Question?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _questionService.DeleteQuestionAsync(missingId));
    }
}
