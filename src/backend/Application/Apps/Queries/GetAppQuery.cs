using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Apps.Queries;

public record GetAppQuery(string KeycloakUserId, string AppName) : IQuery<AppDto?>;

public record AppDto(string Name, string AppType, string Status, string? Url, DateTime? LastActiveAt);
