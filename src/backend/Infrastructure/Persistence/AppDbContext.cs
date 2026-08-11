using AiLearningPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiLearningPlatform.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<LearningTask> Tasks => Set<LearningTask>();
    public DbSet<App> Apps => Set<App>();
    public DbSet<ProgressRecord> ProgressRecords => Set<ProgressRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
