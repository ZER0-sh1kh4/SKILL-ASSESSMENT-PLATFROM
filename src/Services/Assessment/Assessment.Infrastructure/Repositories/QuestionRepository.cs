using Assessment.Application.Interfaces;
using Assessment.Domain.Entities;
using Assessment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Assessment.Infrastructure.Repositories;

public class QuestionRepository : IQuestionRepository
{
    private readonly AssessmentDbContext _context;

    public QuestionRepository(AssessmentDbContext context)
    {
        _context = context;
    }

    public async Task<Question?> GetByIdAsync(Guid id)
    {
        return await _context.Questions.AsNoTracking().FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<IEnumerable<Question>> GetAllAsync()
    {
        return await _context.Questions.AsNoTracking().ToListAsync();
    }

    public async Task<IEnumerable<Question>> GetRandomQuestionsAsync(int count)
    {
        // Order by a random Guid so we get different questions each time (random shuffle trick)
        return await _context.Questions
            .AsNoTracking()
            .OrderBy(question => Guid.NewGuid())
            .Take(count)
            .ToListAsync();
    }

    public async Task AddAsync(Question question)
    {
        await _context.Questions.AddAsync(question);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Question question)
    {
        _context.Questions.Update(question);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var question = await _context.Questions.FindAsync(id);
        if (question != null)
        {
            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();
        }
    }
}
