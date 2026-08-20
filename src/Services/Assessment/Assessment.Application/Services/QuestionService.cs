using Assessment.Application.DTOs;
using Assessment.Application.Interfaces;
using Assessment.Domain.Entities;
using Common.Exceptions;

namespace Assessment.Application.Services;

public class QuestionService
{
    private readonly IQuestionRepository _questionRepository;

    public QuestionService(IQuestionRepository questionRepository)
    {
        _questionRepository = questionRepository;
    }

    public async Task<IEnumerable<QuestionDto>> GetAllQuestionsAsync()
    {
        var questions = await _questionRepository.GetAllAsync();
        return questions.Select(MapToDto);
    }

    public async Task<QuestionDto> GetQuestionByIdAsync(Guid id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null)
        {
            throw new NotFoundException($"Question with ID '{id}' was not found.");
        }
        return MapToDto(question);
    }

    public async Task<QuestionDto> CreateQuestionAsync(QuestionDto dto)
    {
        var question = new Question
        {
            Id = Guid.NewGuid(),
            Text = dto.Text,
            OptionA = dto.OptionA,
            OptionB = dto.OptionB,
            OptionC = dto.OptionC,
            OptionD = dto.OptionD,
            CorrectOption = dto.CorrectOption.ToUpper(),
            Points = dto.Points,
            Difficulty = dto.Difficulty,
            CreatedAt = DateTime.UtcNow
        };

        await _questionRepository.AddAsync(question);
        return MapToDto(question);
    }

    public async Task<QuestionDto> UpdateQuestionAsync(Guid id, QuestionDto dto)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null)
        {
            throw new NotFoundException($"Question with ID '{id}' was not found.");
        }

        question.Text = dto.Text;
        question.OptionA = dto.OptionA;
        question.OptionB = dto.OptionB;
        question.OptionC = dto.OptionC;
        question.OptionD = dto.OptionD;
        question.CorrectOption = dto.CorrectOption.ToUpper();
        question.Points = dto.Points;
        question.Difficulty = dto.Difficulty;

        await _questionRepository.UpdateAsync(question);
        return MapToDto(question);
    }

    public async Task DeleteQuestionAsync(Guid id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null)
        {
            throw new NotFoundException($"Question with ID '{id}' was not found.");
        }

        await _questionRepository.DeleteAsync(id);
    }

    private static QuestionDto MapToDto(Question question)
    {
        var dto = new QuestionDto();
        dto.Id = question.Id;
        dto.Text = question.Text;
        dto.OptionA = question.OptionA;
        dto.OptionB = question.OptionB;
        dto.OptionC = question.OptionC;
        dto.OptionD = question.OptionD;
        dto.CorrectOption = question.CorrectOption;
        dto.Points = question.Points;
        dto.Difficulty = question.Difficulty;
        return dto;
    }
}
