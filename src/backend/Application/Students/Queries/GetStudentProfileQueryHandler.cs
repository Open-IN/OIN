using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.Students.Queries;

public class GetStudentProfileQueryHandler(IStudentRepository studentRepo)
    : IQueryHandler<GetStudentProfileQuery, StudentProfileDto?>
{
    public async Task<StudentProfileDto?> HandleAsync(GetStudentProfileQuery query, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(query.KeycloakUserId, ct);
        if (student is null) return null;

        return new StudentProfileDto(
            student.Id,
            student.GitHubUsername,
            student.Email,
            student.Level.ToString(),
            student.CurrentModuleId);
    }
}
