using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.Tasks.Queries;

public class GetTaskQueryHandler(
    IStudentRepository studentRepo,
    ITaskRepository taskRepo)
    : IQueryHandler<GetTaskQuery, TaskDto?>
{
    public async Task<TaskDto?> HandleAsync(GetTaskQuery query, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(query.KeycloakUserId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var task = await taskRepo.GetByIdAsync(query.TaskId, ct);
        if (task is null || task.StudentId != student.Id) return null;

        return new TaskDto(
            task.Id,
            task.GitHubIssueNumber,
            task.Title,
            task.Status.ToString(),
            task.Difficulty.ToString(),
            task.AssignedAt);
    }
}
