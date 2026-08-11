using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.Apps.Commands;

public class DeleteAppCommandHandler(
    IStudentRepository studentRepo,
    IAppRepository appRepo,
    IDeepAgentsClient deepAgents)
    : ICommandHandler<DeleteAppCommand, Unit>
{
    public async Task<Unit> HandleAsync(DeleteAppCommand command, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(command.KeycloakUserId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var app = await appRepo.GetByNameAsync(command.AppName, ct)
            ?? throw new InvalidOperationException("App not found.");

        if (app.UserId != student.Id)
            throw new UnauthorizedAccessException("App does not belong to this student.");

        await deepAgents.ScaleAsync(command.AppName, replicas: 0, ct);
        app.MarkDeleted();
        await appRepo.UpdateAsync(app, ct);

        return Unit.Value;
    }
}
