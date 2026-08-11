namespace AiLearningPlatform.Domain.Events;

public record AppScaledToZeroEvent(Guid AppId, string AppName);
