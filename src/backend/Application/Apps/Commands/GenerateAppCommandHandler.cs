using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;
using AiLearningPlatform.Domain.Entities;

namespace AiLearningPlatform.Application.Apps.Commands;

public class GenerateAppCommandHandler(
    IStudentRepository studentRepo,
    IAppRepository appRepo,
    IDeepAgentsClient deepAgents)
    : ICommandHandler<GenerateAppCommand, GenerateAppResult>
{
    public async Task<GenerateAppResult> HandleAsync(GenerateAppCommand command, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(command.KeycloakUserId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var appName = $"app-{Guid.NewGuid():N}"[..16];
        var result = await deepAgents.GenerateAsync(appName, command.Prompt, command.AppType, student.Id.ToString(), ct);

        var app = App.Create(student.Id, appName, command.AppType);
        await appRepo.AddAsync(app, ct);

        return new GenerateAppResult(result.AppName, result.Url, result.Status);
    }
}
