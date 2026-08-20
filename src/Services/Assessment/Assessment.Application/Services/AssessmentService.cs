using Assessment.Application.DTOs;
using Assessment.Application.Interfaces;
using Assessment.Domain.Entities;
using Common.Exceptions;

namespace Assessment.Application.Services;

public class AssessmentService
{
    private readonly IAssessmentRepository _assessmentRepository;
    private readonly IQuestionRepository _questionRepository;

    public AssessmentService(IAssessmentRepository assessmentRepository, IQuestionRepository questionRepository)
    {
        _assessmentRepository = assessmentRepository;
        _questionRepository = questionRepository;
    }

    public async Task<AssessmentAttemptDto> StartAssessmentAsync(Guid userId, StartAssessmentRequest request)
    {
        if (userId == Guid.Empty)
        {
            throw new BadRequestException("User ID is required to start an assessment.");
        }

        var count = request.QuestionCount ?? 5;
        var questions = (await _questionRepository.GetRandomQuestionsAsync(count)).ToList();

        if (!questions.Any())
        {
            throw new BadRequestException("No questions available to start the assessment.");
        }

        var attempt = new AssessmentAttempt
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            StartedAt = DateTime.UtcNow,
            IsSubmitted = false,
            Questions = questions
        };

        await _assessmentRepository.AddAttemptAsync(attempt);
        return MapToAttemptDto(attempt);
    }

    public async Task<AssessmentAttemptDto> GetAttemptAsync(Guid attemptId)
    {
        var attempt = await _assessmentRepository.GetAttemptByIdAsync(attemptId);
        if (attempt == null)
        {
            throw new NotFoundException($"Assessment attempt with ID '{attemptId}' was not found.");
        }
        return MapToAttemptDto(attempt);
    }

    public async Task<AssessmentAttempt?> GetAttemptEntityAsync(Guid attemptId)
    {
        return await _assessmentRepository.GetAttemptByIdAsync(attemptId);
    }

    public static AssessmentAttemptDto MapToAttemptDto(AssessmentAttempt attempt)
    {
        return new AssessmentAttemptDto
        {
            Id = attempt.Id,
            UserId = attempt.UserId,
            StartedAt = attempt.StartedAt,
            CompletedAt = attempt.CompletedAt,
            IsSubmitted = attempt.IsSubmitted,
            Questions = attempt.Questions.Select(q => new CandidateQuestionDto
            {
                Id = q.Id,
                Text = q.Text,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                Points = q.Points,
                Difficulty = q.Difficulty
            }).ToList()
        };
    }
}
