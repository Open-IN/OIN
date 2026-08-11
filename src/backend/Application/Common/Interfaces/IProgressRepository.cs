using AiLearningPlatform.Domain.Entities;

namespace AiLearningPlatform.Application.Common.Interfaces;

public interface IProgressRepository
{
    Task<ProgressRecord?> GetByStudentAndModuleAsync(Guid studentId, Guid moduleId, CancellationToken ct = default);
    Task AddAsync(ProgressRecord record, CancellationToken ct = default);
    Task UpdateAsync(ProgressRecord record, CancellationToken ct = default);
}
