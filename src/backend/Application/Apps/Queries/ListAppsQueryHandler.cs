using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.Apps.Queries;

public class ListAppsQueryHandler(
    IStudentRepository studentRepo,
    IAppRepository appRepo)
    : IQueryHandler<ListAppsQuery, IReadOnlyList<AppDto>>
{
    public async Task<IReadOnlyList<AppDto>> HandleAsync(ListAppsQuery query, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(query.KeycloakUserId, ct)
            ?? throw new InvalidOperationException("Student not found.");

        var apps = await appRepo.GetByUserIdAsync(student.Id, ct);

        return apps
            .Where(a => a.Status != Domain.Entities.AppStatus.Deleted)
            .Select(a => new AppDto(a.Name, a.AppType.ToString(), a.Status.ToString(), a.Url, a.LastActiveAt))
            .ToList();
    }
}
