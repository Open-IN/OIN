using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.AI.Queries;

public class GetHintQueryHandler(
    IStudentRepository studentRepo,
    ITaskRepository taskRepo,
    IGeminiClient gemini)
    : IQueryHandler<GetHintQuery, string>
{
    public async Task<string> HandleAsync(GetHintQuery query, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(query.KeycloakUserId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var task = await taskRepo.GetByIdAsync(query.TaskId, ct)
            ?? throw new InvalidOperationException("Task not found.");

        if (task.StudentId != student.Id)
            throw new UnauthorizedAccessException("Task does not belong to this student.");

        return await gemini.GetHintAsync(task.Title, ct);
    }
}
