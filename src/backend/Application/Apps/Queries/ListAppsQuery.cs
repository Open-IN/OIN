using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Apps.Queries;

public record ListAppsQuery(string KeycloakUserId) : IQuery<IReadOnlyList<AppDto>>;
