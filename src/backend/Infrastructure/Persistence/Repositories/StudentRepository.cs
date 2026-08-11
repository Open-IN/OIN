using AiLearningPlatform.Application.Common.Interfaces;
using AiLearningPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiLearningPlatform.Infrastructure.Persistence.Repositories;

public class StudentRepository(AppDbContext db) : IStudentRepository
{
    public Task<Student?> GetByIdAsync(Guid id, CancellationToken ct = default) => db.Students.FirstOrDefaultAsync(s => s.Id == id, ct);
    public Task<Student?> GetByKeycloakUserIdAsync(string keycloakUserId, CancellationToken ct = default) => db.Students.FirstOrDefaultAsync(s => s.KeycloakUserId == keycloakUserId, ct);
    public async Task<IEnumerable<Student>> GetByModuleIdAsync(Guid moduleId, CancellationToken ct = default) => await db.Students.Where(s => s.CurrentModuleId == moduleId).ToListAsync(ct);
    public async Task AddAsync(Student student, CancellationToken ct = default) { db.Students.Add(student); await db.SaveChangesAsync(ct); }
    public async Task UpdateAsync(Student student, CancellationToken ct = default) { db.Students.Update(student); await db.SaveChangesAsync(ct); }
}
