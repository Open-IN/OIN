using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Students.Commands;

public record RegisterStudentCommand(string KeycloakUserId, string GitHubUsername, string Email)
    : ICommand<Guid>;
