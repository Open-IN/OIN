using AiLearningPlatform.Domain.Entities;

namespace AiLearningPlatform.Application.Common.Interfaces;

public interface ITaskRepository
{
    Task<LearningTask?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<LearningTask?> GetByGitHubIssueNumberAsync(int issueNumber, CancellationToken ct = default);
    Task<IEnumerable<LearningTask>> GetByStudentIdAsync(Guid studentId, CancellationToken ct = default);
    Task AddAsync(LearningTask task, CancellationToken ct = default);
    Task UpdateAsync(LearningTask task, CancellationToken ct = default);
}
