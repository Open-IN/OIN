using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.AI.Queries;

public record GetHintQuery(string KeycloakUserId, Guid TaskId) : IQuery<string>;
