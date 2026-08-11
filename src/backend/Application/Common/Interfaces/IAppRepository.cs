using AiLearningPlatform.Domain.Entities;

namespace AiLearningPlatform.Application.Common.Interfaces;

public interface IAppRepository
{
    Task<App?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<IEnumerable<App>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(App app, CancellationToken ct = default);
    Task UpdateAsync(App app, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
