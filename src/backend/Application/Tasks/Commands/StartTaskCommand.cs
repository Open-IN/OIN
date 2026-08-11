using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Tasks.Commands;

public record StartTaskCommand(string KeycloakUserId, Guid TaskId) : ICommand<Unit>;
