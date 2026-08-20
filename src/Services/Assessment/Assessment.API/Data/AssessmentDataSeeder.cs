using Assessment.Domain.Entities;
using Assessment.Domain.Enums;
using Assessment.Infrastructure.Persistence;

namespace Assessment.API.Data;

/// <summary>
/// Creates optional sample questions for local development only.
/// </summary>
public static class AssessmentDataSeeder
{
    public static void SeedSampleQuestions(AssessmentDbContext context)
    {
        context.Questions.AddRange(
            CreateQuestion("What is the primary benefit of Dependency Injection in C#?", "Faster execution speed", "Decoupling of software components and improved testability", "Automatic memory allocation", "Bypassing compilation checks", "B", 10, DifficultyLevel.Easy),
            CreateQuestion("Which middleware component is used to forward requests in Ocelot API Gateway?", "UseOcelot", "UseGateway", "UseRoutingProxy", "UseHttpReverse", "A", 10, DifficultyLevel.Medium),
            CreateQuestion("In Entity Framework Core, which method applies unapplied EF Core migrations to the database automatically at startup?", "Database.EnsureCreated()", "Database.Migrate()", "Database.Update()", "Database.Sync()", "B", 10, DifficultyLevel.Medium),
            CreateQuestion("What keyword is used in C# async methods to pause execution until an asynchronous task completes?", "wait", "yield", "await", "async", "C", 5, DifficultyLevel.Easy),
            CreateQuestion("Which HTTP status code signifies that a resource requested by the client was not found on the server?", "200 OK", "400 Bad Request", "401 Unauthorized", "404 Not Found", "D", 5, DifficultyLevel.Easy),
            CreateQuestion("Which service lifetime in ASP.NET Core creates a single instance per HTTP request lifecycle?", "Transient", "Scoped", "Singleton", "ScopedRequest", "B", 10, DifficultyLevel.Medium),
            CreateQuestion("What is the primary role of an API Gateway microservice pattern?", "Direct client access to microservice databases", "Unified entry point, request routing, security, and load balancing", "Compiling backend source code on demand", "Replacing front-end web applications", "B", 10, DifficultyLevel.Medium),
            CreateQuestion("What is the purpose of JWT (JSON Web Tokens) in distributed RESTful web APIs?", "Encrypting all database columns at rest", "Stateless user authentication and claim propagation across microservices", "Replacing HTTPS transport encryption", "Storing binary image assets", "B", 15, DifficultyLevel.Hard));

        context.SaveChanges();
    }

    private static Question CreateQuestion(
        string text,
        string optionA,
        string optionB,
        string optionC,
        string optionD,
        string correctOption,
        int points,
        DifficultyLevel difficulty) => new()
        {
            Id = Guid.NewGuid(),
            Text = text,
            OptionA = optionA,
            OptionB = optionB,
            OptionC = optionC,
            OptionD = optionD,
            CorrectOption = correctOption,
            Points = points,
            Difficulty = difficulty
        };
}
