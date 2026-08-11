using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.Tasks.Queries;

public class GetStudentTasksQueryHandler(
    IStudentRepository studentRepo,
    ITaskRepository taskRepo)
    : IQueryHandler<GetStudentTasksQuery, IReadOnlyList<TaskDto>>
{
    public async Task<IReadOnlyList<TaskDto>> HandleAsync(GetStudentTasksQuery query, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(query.KeycloakUserId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var tasks = await taskRepo.GetByStudentIdAsync(student.Id, ct);

        return tasks.Select(t => new TaskDto(
            t.Id,
            t.GitHubIssueNumber,
            t.Title,
            t.Status.ToString(),
            t.Difficulty.ToString(),
            t.AssignedAt)).ToList();
    }
}
