namespace AiLearningPlatform.Domain.Events;

public record AppDeployedEvent(Guid AppId, string AppName, string Url, string AppType);
