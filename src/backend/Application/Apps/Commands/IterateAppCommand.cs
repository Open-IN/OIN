using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Apps.Commands;

public record IterateAppCommand(string KeycloakUserId, string AppName, string Prompt)
    : ICommand<IterateAppResult>;

public record IterateAppResult(string AppName, string Status);
