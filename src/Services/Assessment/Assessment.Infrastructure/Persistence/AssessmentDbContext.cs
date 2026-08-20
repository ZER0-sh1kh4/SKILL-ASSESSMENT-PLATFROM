using Assessment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Assessment.Infrastructure.Persistence;

public class AssessmentDbContext : DbContext
{
    public AssessmentDbContext(DbContextOptions<AssessmentDbContext> options) : base(options)
    {
    }

    public DbSet<Question> Questions => Set<Question>();
    public DbSet<AssessmentAttempt> AssessmentAttempts => Set<AssessmentAttempt>();
    public DbSet<AssessmentResult> AssessmentResults => Set<AssessmentResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(q => q.Id);
            entity.Property(q => q.Text).IsRequired();
            entity.Property(q => q.CorrectOption).IsRequired().HasMaxLength(5);
            entity.Property(q => q.Difficulty).HasConversion<string>();
        });

        modelBuilder.Entity<AssessmentAttempt>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasMany(a => a.Questions).WithMany();
        });

        modelBuilder.Entity<AssessmentResult>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.HasIndex(r => r.AssessmentAttemptId).IsUnique();
        });
    }
}
