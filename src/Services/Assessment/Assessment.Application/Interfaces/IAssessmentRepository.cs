using Assessment.Domain.Entities;

namespace Assessment.Application.Interfaces;

public interface IAssessmentRepository
{
    Task<AssessmentAttempt?> GetAttemptByIdAsync(Guid id);
    Task AddAttemptAsync(AssessmentAttempt attempt);
    Task UpdateAttemptAsync(AssessmentAttempt attempt);
    Task<AssessmentResult?> GetResultByAttemptIdAsync(Guid attemptId);
    Task<IEnumerable<AssessmentResult>> GetResultsByUserIdAsync(Guid userId);
    Task<IEnumerable<AssessmentResult>> GetAllResultsAsync();
    Task AddResultAsync(AssessmentResult result);
}
