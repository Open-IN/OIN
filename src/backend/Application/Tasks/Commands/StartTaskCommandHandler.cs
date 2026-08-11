using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.Tasks.Commands;

public class StartTaskCommandHandler(
    IStudentRepository studentRepo,
    ITaskRepository taskRepo)
    : ICommandHandler<StartTaskCommand, Unit>
{
    public async Task<Unit> HandleAsync(StartTaskCommand command, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(command.KeycloakUserId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var task = await taskRepo.GetByIdAsync(command.TaskId, ct)
            ?? throw new InvalidOperationException("Task not found.");

        if (task.StudentId != student.Id)
            throw new UnauthorizedAccessException("Task does not belong to this student.");

        task.Start();
        await taskRepo.UpdateAsync(task, ct);

        return Unit.Value;
    }
}
