using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.Apps.Commands;

public class IterateAppCommandHandler(
    IStudentRepository studentRepo,
    IAppRepository appRepo,
    IDeepAgentsClient deepAgents)
    : ICommandHandler<IterateAppCommand, IterateAppResult>
{
    public async Task<IterateAppResult> HandleAsync(IterateAppCommand command, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(command.KeycloakUserId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var app = await appRepo.GetByNameAsync(command.AppName, ct)
            ?? throw new InvalidOperationException("App not found.");

        if (app.UserId != student.Id)
            throw new UnauthorizedAccessException("App does not belong to this student.");

        var result = await deepAgents.GenerateAsync(command.AppName, command.Prompt, app.AppType.ToString(), student.Id.ToString(), ct);

        return new IterateAppResult(result.AppName, result.Status);
    }
}
