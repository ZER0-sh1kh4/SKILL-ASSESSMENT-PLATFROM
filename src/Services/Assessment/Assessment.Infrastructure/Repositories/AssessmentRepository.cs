using Assessment.Application.Interfaces;
using Assessment.Domain.Entities;
using Assessment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Assessment.Infrastructure.Repositories;

public class AssessmentRepository : IAssessmentRepository
{
    private readonly AssessmentDbContext _context;

    public AssessmentRepository(AssessmentDbContext context)
    {
        _context = context;
    }

    public async Task<AssessmentAttempt?> GetAttemptByIdAsync(Guid id)
    {
        return await _context.AssessmentAttempts
            .Include(a => a.Questions)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAttemptAsync(AssessmentAttempt attempt)
    {
        // The questions were loaded from the database earlier (without tracking).
        // We need to "Attach" them here so EF Core knows they already exist in the DB
        // and does NOT try to insert them again as new rows.
        foreach (var question in attempt.Questions)
        {
            _context.Questions.Attach(question);
        }

        await _context.AssessmentAttempts.AddAsync(attempt);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAttemptAsync(AssessmentAttempt attempt)
    {
        _context.AssessmentAttempts.Update(attempt);
        await _context.SaveChangesAsync();
    }

    public async Task<AssessmentResult?> GetResultByAttemptIdAsync(Guid attemptId)
    {
        return await _context.AssessmentResults
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.AssessmentAttemptId == attemptId);
    }

    public async Task<IEnumerable<AssessmentResult>> GetResultsByUserIdAsync(Guid userId)
    {
        return await _context.AssessmentResults
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.EvaluatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<AssessmentResult>> GetAllResultsAsync()
    {
        return await _context.AssessmentResults
            .AsNoTracking()
            .OrderByDescending(r => r.EvaluatedAt)
            .ToListAsync();
    }

    public async Task AddResultAsync(AssessmentResult result)
    {
        await _context.AssessmentResults.AddAsync(result);
        await _context.SaveChangesAsync();
    }
}
