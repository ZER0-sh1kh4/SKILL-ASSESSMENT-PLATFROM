using Assessment.Domain.Entities;

namespace Assessment.Application.Interfaces;

public interface IQuestionRepository
{
    Task<Question?> GetByIdAsync(Guid id);
    Task<IEnumerable<Question>> GetAllAsync();
    Task<IEnumerable<Question>> GetRandomQuestionsAsync(int count);
    Task AddAsync(Question question);
    Task UpdateAsync(Question question);
    Task DeleteAsync(Guid id);
}
