namespace AiLearningPlatform.Domain.Events;

public record TaskCompletedEvent(Guid StudentId, Guid TaskId, int GitHubIssueNumber);
