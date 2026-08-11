using AiLearningPlatform.Application.Common.CQRS;

namespace AiLearningPlatform.Application.Students.Queries;

public record GetStudentProgressQuery(string KeycloakUserId) : IQuery<StudentProgressDto?>;

public record StudentProgressDto(Guid StudentId, Guid ModuleId, int TasksCompleted, int TotalTasks, string Level);
