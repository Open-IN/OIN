using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Students.Queries;

public record GetStudentProfileQuery(string KeycloakUserId) : IQuery<StudentProfileDto?>;

public record StudentProfileDto(Guid Id, string GitHubUsername, string Email, string Level, Guid CurrentModuleId);
