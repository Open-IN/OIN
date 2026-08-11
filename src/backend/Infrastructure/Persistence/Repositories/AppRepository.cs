using AiLearningPlatform.Application.Common.Interfaces;
using AiLearningPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiLearningPlatform.Infrastructure.Persistence.Repositories;

public class AppRepository(AppDbContext db) : IAppRepository
{
    public Task<App?> GetByNameAsync(string name, CancellationToken ct = default) => db.Apps.FirstOrDefaultAsync(a => a.Name == name, ct);
    public async Task<IEnumerable<App>> GetByUserIdAsync(Guid userId, CancellationToken ct = default) => await db.Apps.Where(a => a.UserId == userId).ToListAsync(ct);
    public async Task AddAsync(App app, CancellationToken ct = default) { db.Apps.Add(app); await db.SaveChangesAsync(ct); }
    public async Task UpdateAsync(App app, CancellationToken ct = default) { db.Apps.Update(app); await db.SaveChangesAsync(ct); }
    public async Task DeleteAsync(Guid id, CancellationToken ct = default) { var app = await db.Apps.FindAsync(new object[] { id }, ct); if (app != null) { db.Apps.Remove(app); await db.SaveChangesAsync(ct); } }
}
