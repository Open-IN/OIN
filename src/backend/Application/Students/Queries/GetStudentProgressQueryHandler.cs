using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.Students.Queries;

public class GetStudentProgressQueryHandler(
    IStudentRepository studentRepo,
    IProgressRepository progressRepo)
    : IQueryHandler<GetStudentProgressQuery, StudentProgressDto?>
{
    public async Task<StudentProgressDto?> HandleAsync(GetStudentProgressQuery query, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(query.KeycloakUserId, ct);
        if (student is null) return null;

        var progress = await progressRepo.GetByStudentAndModuleAsync(student.Id, student.CurrentModuleId, ct);
        if (progress is null) return null;

        return new StudentProgressDto(
            student.Id,
            student.CurrentModuleId,
            progress.TasksCompleted,
            progress.TotalTasks,
            student.Level.ToString());
    }
}
