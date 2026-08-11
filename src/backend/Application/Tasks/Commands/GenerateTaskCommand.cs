using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Tasks.Commands;

public record GenerateTaskCommand(Guid StudentId) : ICommand<GenerateTaskResult>;

public record GenerateTaskResult(int GitHubIssueNumber, string IssueUrl);
