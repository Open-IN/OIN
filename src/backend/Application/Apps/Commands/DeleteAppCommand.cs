using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Apps.Commands;

public record DeleteAppCommand(string KeycloakUserId, string AppName) : ICommand<Unit>;
