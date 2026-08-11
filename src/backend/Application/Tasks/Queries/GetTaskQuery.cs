using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Tasks.Queries;

public record GetTaskQuery(string KeycloakUserId, Guid TaskId) : IQuery<TaskDto?>;
