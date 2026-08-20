using Assessment.Application.DTOs;
using Assessment.Application.Interfaces;
using Assessment.Domain.Entities;
using Common.Exceptions;

namespace Assessment.Application.Services;

public class ScoringService
{
    private readonly IAssessmentRepository _assessmentRepository;

    public ScoringService(IAssessmentRepository assessmentRepository)
    {
        _assessmentRepository = assessmentRepository;
    }

    public async Task<ResultResponse> SubmitAndScoreAssessmentAsync(Guid requestingUserId, bool isAdmin, SubmitAssessmentRequest request)
    {
        if (request.AssessmentAttemptId == Guid.Empty)
        {
            throw new BadRequestException("Assessment attempt ID is required.");
        }

        var attempt = await _assessmentRepository.GetAttemptByIdAsync(request.AssessmentAttemptId);
        if (attempt == null)
        {
            throw new NotFoundException($"Assessment attempt '{request.AssessmentAttemptId}' not found.");
        }

        if (attempt.IsSubmitted)
        {
            throw new BadRequestException($"Assessment attempt '{request.AssessmentAttemptId}' has already been submitted.");
        }

        if (!isAdmin && attempt.UserId != requestingUserId)
        {
            throw new ForbiddenException("You can only submit your own assessment attempts.");
        }

        // Check that all submitted answers have unique, non-empty question IDs
        // We track IDs we've already seen using a plain list
        var seenQuestionIds = new List<Guid>();
        bool hasDuplicate = false;
        foreach (var answer in request.Answers)
        {
            if (answer.QuestionId == Guid.Empty || seenQuestionIds.Contains(answer.QuestionId))
            {
                hasDuplicate = true;
                break;
            }
            seenQuestionIds.Add(answer.QuestionId);
        }
        if (hasDuplicate)
        {
            throw new BadRequestException("Each submitted answer must have a unique, valid question ID.");
        }

        // Check that every submitted answer belongs to a question in this assessment attempt
        // Build a plain list of valid question IDs for this attempt
        var attemptQuestionIds = new List<Guid>();
        foreach (var question in attempt.Questions)
        {
            attemptQuestionIds.Add(question.Id);
        }

        foreach (var answer in request.Answers)
        {
            if (!attemptQuestionIds.Contains(answer.QuestionId))
            {
                throw new BadRequestException("Submitted answers contain a question that is not part of this assessment.");
            }
        }

        int totalScore = 0;
        int maxPossibleScore = 0;

        foreach (var question in attempt.Questions)
        {
            maxPossibleScore += question.Points;
            var submittedAnswer = request.Answers.FirstOrDefault(a => a.QuestionId == question.Id);

            if (submittedAnswer is not null && !string.IsNullOrWhiteSpace(submittedAnswer.SelectedOption) &&
                string.Equals(submittedAnswer.SelectedOption.Trim(), question.CorrectOption.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                totalScore += question.Points;
            }
        }

        double percentage = maxPossibleScore > 0 ? Math.Round((double)totalScore / maxPossibleScore * 100, 2) : 0;
        bool passed = percentage >= 60.0;

        attempt.IsSubmitted = true;
        attempt.CompletedAt = DateTime.UtcNow;
        await _assessmentRepository.UpdateAttemptAsync(attempt);

        var result = new AssessmentResult
        {
            Id = Guid.NewGuid(),
            AssessmentAttemptId = attempt.Id,
            UserId = attempt.UserId,
            TotalScore = totalScore,
            MaxPossibleScore = maxPossibleScore,
            Percentage = percentage,
            Passed = passed,
            EvaluatedAt = DateTime.UtcNow
        };

        await _assessmentRepository.AddResultAsync(result);

        return new ResultResponse
        {
            Id = result.Id,
            AssessmentAttemptId = result.AssessmentAttemptId,
            UserId = result.UserId,
            TotalScore = result.TotalScore,
            MaxPossibleScore = result.MaxPossibleScore,
            Percentage = result.Percentage,
            Passed = result.Passed,
            EvaluatedAt = result.EvaluatedAt
        };
    }

    public async Task<ResultResponse> GetResultByAttemptIdAsync(Guid attemptId)
    {
        var result = await _assessmentRepository.GetResultByAttemptIdAsync(attemptId);
        if (result == null)
        {
            throw new NotFoundException($"Result for assessment attempt '{attemptId}' was not found.");
        }

        return new ResultResponse
        {
            Id = result.Id,
            AssessmentAttemptId = result.AssessmentAttemptId,
            UserId = result.UserId,
            TotalScore = result.TotalScore,
            MaxPossibleScore = result.MaxPossibleScore,
            Percentage = result.Percentage,
            Passed = result.Passed,
            EvaluatedAt = result.EvaluatedAt
        };
    }

    public async Task<IEnumerable<ResultResponse>> GetResultsByUserIdAsync(Guid userId)
    {
        var results = await _assessmentRepository.GetResultsByUserIdAsync(userId);
        return results.Select(r => new ResultResponse
        {
            Id = r.Id,
            AssessmentAttemptId = r.AssessmentAttemptId,
            UserId = r.UserId,
            TotalScore = r.TotalScore,
            MaxPossibleScore = r.MaxPossibleScore,
            Percentage = r.Percentage,
            Passed = r.Passed,
            EvaluatedAt = r.EvaluatedAt
        });
    }

    public async Task<IEnumerable<ResultResponse>> GetAllResultsAsync()
    {
        var results = await _assessmentRepository.GetAllResultsAsync();
        return results.Select(r => new ResultResponse
        {
            Id = r.Id,
            AssessmentAttemptId = r.AssessmentAttemptId,
            UserId = r.UserId,
            TotalScore = r.TotalScore,
            MaxPossibleScore = r.MaxPossibleScore,
            Percentage = r.Percentage,
            Passed = r.Passed,
            EvaluatedAt = r.EvaluatedAt
        });
    }
}
