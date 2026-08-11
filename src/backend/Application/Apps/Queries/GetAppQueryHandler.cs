using AiLearningPlatform.Application.Common.CQRS;
using AiLearningPlatform.Application.Common.Interfaces;

namespace AiLearningPlatform.Application.Apps.Queries;

public class GetAppQueryHandler(
    IStudentRepository studentRepo,
    IAppRepository appRepo)
    : IQueryHandler<GetAppQuery, AppDto?>
{
    public async Task<AppDto?> HandleAsync(GetAppQuery query, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByKeycloakUserIdAsync(query.KeycloakUserId, ct);
        if (student is null) return null;

        var app = await appRepo.GetByNameAsync(query.AppName, ct);
        if (app is null || app.UserId != student.Id) return null;

        return new AppDto(app.Name, app.AppType.ToString(), app.Status.ToString(), app.Url, app.LastActiveAt);
    }
}
