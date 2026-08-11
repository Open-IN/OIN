using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Tasks.Queries;

public record GetStudentTasksQuery(string KeycloakUserId) : IQuery<IReadOnlyList<TaskDto>>;

public record TaskDto(Guid Id, int GitHubIssueNumber, string Title, string Status, string Difficulty, DateTime AssignedAt);
