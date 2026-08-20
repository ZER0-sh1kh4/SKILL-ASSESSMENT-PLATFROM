using Assessment.Application.Services;
using Assessment.Application.DTOs;
using Assessment.Domain.Entities;
using Assessment.Infrastructure.Persistence;
using Assessment.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Assessment.Tests;

public class AssessmentRepositoryTests
{
    [Fact]
    public async Task StartAssessmentAsync_PersistsExistingQuestionsWithoutDuplicateKeyError()
    {
        var options = new DbContextOptionsBuilder<AssessmentDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AssessmentDbContext(options);
        var question = new Question
        {
            Id = Guid.NewGuid(),
            Text = "Question",
            OptionA = "A",
            OptionB = "B",
            OptionC = "C",
            OptionD = "D",
            CorrectOption = "A",
            Points = 10
        };
        context.Questions.Add(question);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var service = new AssessmentService(
            new AssessmentRepository(context),
            new QuestionRepository(context));

        var attempt = await service.StartAssessmentAsync(Guid.NewGuid(), new StartAssessmentRequest { QuestionCount = 1 });

        Assert.Single(attempt.Questions);
        Assert.Equal(1, await context.AssessmentAttempts.CountAsync());
        Assert.Equal(1, await context.Questions.CountAsync());
    }
}
