using Assessment.Application.DTOs;
using Assessment.Application.Interfaces;
using Assessment.Application.Services;
using Assessment.Domain.Entities;
using Assessment.Domain.Enums;
using Moq;
using Common.Exceptions;
using Xunit;

namespace Assessment.Tests;

public class AssessmentServiceTests
{
    private readonly Mock<IAssessmentRepository> _assessmentRepoMock;
    private readonly Mock<IQuestionRepository> _questionRepoMock;
    private readonly AssessmentService _assessmentService;

    public AssessmentServiceTests()
    {
        _assessmentRepoMock = new Mock<IAssessmentRepository>();
        _questionRepoMock = new Mock<IQuestionRepository>();

        _assessmentService = new AssessmentService(
            _assessmentRepoMock.Object,
            _questionRepoMock.Object
        );
    }

    [Fact]
    public async Task StartAssessmentAsync_ShouldCreateAttempt_WhenQuestionsExist()
    {
        // Arrange
        var questions = new List<Question>
        {
            new() { Id = Guid.NewGuid(), Text = "Sample Question", Points = 5, Difficulty = DifficultyLevel.Easy }
        };

        _questionRepoMock.Setup(q => q.GetRandomQuestionsAsync(It.IsAny<int>())).ReturnsAsync(questions);

        var userId = Guid.NewGuid();
        var request = new StartAssessmentRequest
        {
            QuestionCount = 5
        };

        // Act
        var attempt = await _assessmentService.StartAssessmentAsync(userId, request);

        // Assert
        Assert.NotNull(attempt);
        Assert.Equal(userId, attempt.UserId);
        Assert.Single(attempt.Questions);
        Assert.False(attempt.IsSubmitted);
        _assessmentRepoMock.Verify(a => a.AddAttemptAsync(It.IsAny<AssessmentAttempt>()), Times.Once);
    }

    [Fact]
    public async Task StartAssessmentAsync_ShouldUseDefaultCount_WhenQuestionCountIsNull()
    {
        // Arrange
        var questions = new List<Question>
        {
            new() { Id = Guid.NewGuid(), Text = "Sample Question 1", Points = 5, Difficulty = DifficultyLevel.Easy }
        };

        _questionRepoMock.Setup(q => q.GetRandomQuestionsAsync(5)).ReturnsAsync(questions);

        var userId = Guid.NewGuid();
        var request = new StartAssessmentRequest { QuestionCount = null };

        // Act
        var attempt = await _assessmentService.StartAssessmentAsync(userId, request);

        // Assert
        Assert.NotNull(attempt);
        _questionRepoMock.Verify(q => q.GetRandomQuestionsAsync(5), Times.Once);
    }

    [Fact]
    public async Task StartAssessmentAsync_ShouldThrowBadRequestException_WhenNoQuestionsAvailable()
    {
        // Arrange
        _questionRepoMock.Setup(q => q.GetRandomQuestionsAsync(It.IsAny<int>())).ReturnsAsync(new List<Question>());

        var request = new StartAssessmentRequest
        {
            QuestionCount = 5
        };

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _assessmentService.StartAssessmentAsync(Guid.NewGuid(), request));
    }
}
