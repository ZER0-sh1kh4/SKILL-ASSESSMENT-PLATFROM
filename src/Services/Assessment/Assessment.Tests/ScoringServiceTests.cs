using Assessment.Application.DTOs;
using Assessment.Application.Interfaces;
using Assessment.Application.Services;
using Assessment.Domain.Entities;
using Assessment.Domain.Enums;
using Moq;
using Common.Exceptions;
using Xunit;

namespace Assessment.Tests;

public class ScoringServiceTests
{
    private readonly Mock<IAssessmentRepository> _assessmentRepoMock;
    private readonly ScoringService _scoringService;

    public ScoringServiceTests()
    {
        _assessmentRepoMock = new Mock<IAssessmentRepository>();
        _scoringService = new ScoringService(_assessmentRepoMock.Object);
    }

    [Fact]
    public async Task SubmitAndScoreAssessmentAsync_ShouldCalculateScoreAndPass_WhenAnswersAreCorrect()
    {
        // Arrange
        var q1 = new Question
        {
            Id = Guid.NewGuid(),
            Text = "Q1",
            CorrectOption = "A",
            Points = 10,
            Difficulty = DifficultyLevel.Easy
        };
        var q2 = new Question
        {
            Id = Guid.NewGuid(),
            Text = "Q2",
            CorrectOption = "B",
            Points = 10,
            Difficulty = DifficultyLevel.Medium
        };

        var attemptId = Guid.NewGuid();
        var attempt = new AssessmentAttempt
        {
            Id = attemptId,
            UserId = Guid.NewGuid(),
            IsSubmitted = false,
            Questions = new List<Question> { q1, q2 }
        };

        var request = new SubmitAssessmentRequest
        {
            AssessmentAttemptId = attemptId,
            Answers = new List<AnswerSubmission>
            {
                new() { QuestionId = q1.Id, SelectedOption = "A" },
                new() { QuestionId = q2.Id, SelectedOption = "B" }
            }
        };

        _assessmentRepoMock.Setup(r => r.GetAttemptByIdAsync(attemptId)).ReturnsAsync(attempt);

        // Act
        var result = await _scoringService.SubmitAndScoreAssessmentAsync(attempt.UserId, false, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(20, result.TotalScore);
        Assert.Equal(20, result.MaxPossibleScore);
        Assert.Equal(100.0, result.Percentage);
        Assert.True(result.Passed);
        Assert.True(attempt.IsSubmitted);
        _assessmentRepoMock.Verify(r => r.AddResultAsync(It.IsAny<AssessmentResult>()), Times.Once);
    }

    [Fact]
    public async Task SubmitAndScoreAssessmentAsync_ShouldThrowBadRequestException_WhenAlreadySubmitted()
    {
        // Arrange
        var attemptId = Guid.NewGuid();
        var attempt = new AssessmentAttempt
        {
            Id = attemptId,
            UserId = Guid.NewGuid(),
            IsSubmitted = true
        };

        var request = new SubmitAssessmentRequest { AssessmentAttemptId = attemptId };
        _assessmentRepoMock.Setup(r => r.GetAttemptByIdAsync(attemptId)).ReturnsAsync(attempt);

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _scoringService.SubmitAndScoreAssessmentAsync(attempt.UserId, false, request));
    }

    [Fact]
    public async Task SubmitAndScoreAssessmentAsync_ShouldThrowForbiddenException_WhenCandidateDoesNotOwnAttempt()
    {
        var attemptId = Guid.NewGuid();
        var attempt = new AssessmentAttempt
        {
            Id = attemptId,
            UserId = Guid.NewGuid(),
            Questions = new List<Question>()
        };
        _assessmentRepoMock.Setup(r => r.GetAttemptByIdAsync(attemptId)).ReturnsAsync(attempt);

        var request = new SubmitAssessmentRequest { AssessmentAttemptId = attemptId };

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            _scoringService.SubmitAndScoreAssessmentAsync(Guid.NewGuid(), false, request));
        _assessmentRepoMock.Verify(r => r.UpdateAttemptAsync(It.IsAny<AssessmentAttempt>()), Times.Never);
    }
}
