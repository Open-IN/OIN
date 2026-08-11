using AiLearningPlatform.Application.Common.Interfaces;
using AiLearningPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiLearningPlatform.Infrastructure.Persistence.Repositories;

public class TaskRepository(AppDbContext db) : ITaskRepository
{
    public Task<LearningTask?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<LearningTask?> GetByGitHubIssueNumberAsync(int issueNumber, CancellationToken ct = default) =>
        db.Tasks.FirstOrDefaultAsync(t => t.GitHubIssueNumber == issueNumber, ct);

    public async Task<IEnumerable<LearningTask>> GetByStudentIdAsync(Guid studentId, CancellationToken ct = default) =>
        await db.Tasks.Where(t => t.StudentId == studentId).OrderByDescending(t => t.AssignedAt).ToListAsync(ct);

    public async Task AddAsync(LearningTask task, CancellationToken ct = default)
    {
        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(LearningTask task, CancellationToken ct = default)
    {
        db.Tasks.Update(task);
        await db.SaveChangesAsync(ct);
    }
}
