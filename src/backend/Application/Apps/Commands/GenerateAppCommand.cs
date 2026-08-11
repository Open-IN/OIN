using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Apps.Commands;

public record GenerateAppCommand(string KeycloakUserId, string Prompt, string AppType)
    : ICommand<GenerateAppResult>;

public record GenerateAppResult(string AppName, string Url, string Status);
