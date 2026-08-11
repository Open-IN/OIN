using AiLearningPlatform.Application.Common.Interfaces;
using AiLearningPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiLearningPlatform.Infrastructure.Persistence.Repositories;

public class ProgressRepository(AppDbContext db) : IProgressRepository
{
    public Task<ProgressRecord?> GetByStudentAndModuleAsync(Guid studentId, Guid moduleId, CancellationToken ct = default) =>
        db.ProgressRecords.FirstOrDefaultAsync(p => p.StudentId == studentId && p.ModuleId == moduleId, ct);

    public async Task AddAsync(ProgressRecord record, CancellationToken ct = default)
    {
        db.ProgressRecords.Add(record);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(ProgressRecord record, CancellationToken ct = default)
    {
        db.ProgressRecords.Update(record);
        await db.SaveChangesAsync(ct);
    }
}
